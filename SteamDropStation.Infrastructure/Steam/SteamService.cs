using Microsoft.Extensions.Logging;
using Microsoft.Win32;
using SteamDropStation.Application.Interfaces;
using System.Diagnostics;
using System.Text.RegularExpressions;

namespace SteamDropStation.Infrastructure.Steam;

public partial class SteamService : IGameInstallationService
{
    private static readonly string[] IgnoredExecutablePrefixes =
    [
        "unins",
        "crash",
        "unitycrashhandler",
        "vc_redist",
        "vcredist",
        "dxsetup"
    ];

    private readonly ILogger<SteamService> _logger;

    public SteamService(ILogger<SteamService> logger)
    {
        _logger = logger;
    }

    public bool IsInstalled(int appId)
    {
        _logger.LogInformation("Verificando instalação do AppID {AppId}.", appId);
        return GetInstallPath(appId) is not null;
    }

    public string? GetInstallPath(int appId)
    {
        if (appId <= 0)
        {
            return null;
        }

        try
        {
            var steamPath = GetSteamPath();

            if (string.IsNullOrWhiteSpace(steamPath))
            {
                _logger.LogWarning("Caminho de instalação da Steam não encontrado no Registro do Windows.");
                return null;
            }

            foreach (var libraryPath in GetLibraryPaths(steamPath))
            {
                var steamAppsPath = Path.Combine(libraryPath, "steamapps");
                var manifestPath = Path.Combine(steamAppsPath, $"appmanifest_{appId}.acf");

                if (!File.Exists(manifestPath))
                {
                    continue;
                }

                var manifestContent = File.ReadAllText(manifestPath);
                var installDir = ParseInstallDir(manifestContent);

                if (string.IsNullOrWhiteSpace(installDir))
                {
                    _logger.LogWarning(
                        "Não foi possível extrair 'installdir' do manifesto {ManifestPath}.",
                        manifestPath);
                    continue;
                }

                var fullInstallPath = Path.Combine(steamAppsPath, "common", installDir);

                if (!Directory.Exists(fullInstallPath))
                {
                    _logger.LogWarning(
                        "Manifesto encontrado em {ManifestPath}, mas o diretório {InstallPath} não existe.",
                        manifestPath,
                        fullInstallPath);
                    continue;
                }

                _logger.LogInformation(
                    "Instalação do AppID {AppId} encontrada em {InstallPath}.",
                    appId,
                    fullInstallPath);

                return fullInstallPath;
            }

            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Erro ao obter o caminho de instalação do jogo. AppId: {AppId}",
                appId);

            return null;
        }
    }

    public bool InstallGame(int appId)
    {
        if (appId <= 0)
        {
            return false;
        }

        try
        {
            _logger.LogInformation("Solicitando instalação via Steam para o AppID {AppId}.", appId);

            Process.Start(new ProcessStartInfo
            {
                FileName = $"steam://install/{appId}",
                UseShellExecute = true
            });

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Erro ao solicitar instalação via Steam. AppId: {AppId}",
                appId);

            return false;
        }
    }

    public void Launch(string gamePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(gamePath);

        if (!Directory.Exists(gamePath))
        {
            throw new DirectoryNotFoundException(
                $"Diretório do jogo não encontrado: {gamePath}");
        }

        var executable = SelectExecutable(gamePath);
        var processName = GetProcessName(executable);

        CloseRunningProcesses(processName);

        _logger.LogInformation(
            "Iniciando executável {Executable} com WorkingDirectory {WorkingDirectory}.",
            executable,
            gamePath);

        Process.Start(new ProcessStartInfo
        {
            FileName = executable,
            WorkingDirectory = gamePath,
            UseShellExecute = true
        });
    }

    internal static string GetProcessName(string executablePath) =>
        Path.GetFileNameWithoutExtension(executablePath);

    internal void CloseRunningProcesses(string processName)
    {
        if (string.IsNullOrWhiteSpace(processName))
        {
            return;
        }

        var currentProcessId = Environment.ProcessId;
        var runningProcesses = Process.GetProcessesByName(processName);

        if (runningProcesses.Length == 0)
        {
            return;
        }

        _logger.LogInformation(
            "Encontrada(s) {Count} instância(s) em execução do processo '{ProcessName}'. Encerrando antes de reiniciar.",
            runningProcesses.Length,
            processName);

        foreach (var process in runningProcesses)
        {
            using (process)
            {
                if (process.Id == currentProcessId)
                {
                    continue;
                }

                try
                {
                    if (process.HasExited)
                    {
                        continue;
                    }

                    _logger.LogInformation(
                        "Encerrando processo '{ProcessName}' (PID {ProcessId}).",
                        processName,
                        process.Id);

                    if (process.CloseMainWindow())
                    {
                        if (process.WaitForExit(3000))
                        {
                            _logger.LogInformation(
                                "Processo '{ProcessName}' (PID {ProcessId}) encerrado normalmente.",
                                processName,
                                process.Id);
                            continue;
                        }
                    }

                    process.Kill(entireProcessTree: true);
                    process.WaitForExit(5000);

                    _logger.LogInformation(
                        "Processo '{ProcessName}' (PID {ProcessId}) finalizado.",
                        processName,
                        process.Id);
                }
                catch (InvalidOperationException)
                {
                    // O processo foi encerrado entre a consulta e a tentativa de fechamento.
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(
                        ex,
                        "Não foi possível encerrar o processo '{ProcessName}' (PID {ProcessId}).",
                        processName,
                        process.Id);
                }
            }
        }
    }

    internal static IReadOnlyList<string> ParseLibraryFolders(string vdfContent)
    {
        var libraries = new List<string>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (Match match in LibraryPathRegex().Matches(vdfContent))
        {
            var rawPath = match.Groups[1].Value;
            var normalizedPath = rawPath.Replace(@"\\", @"\").Trim();

            if (!string.IsNullOrWhiteSpace(normalizedPath) && seen.Add(normalizedPath))
            {
                libraries.Add(normalizedPath);
            }
        }

        return libraries;
    }

    internal static string? ParseInstallDir(string manifestContent)
    {
        var match = InstallDirRegex().Match(manifestContent);
        return match.Success ? match.Groups[1].Value : null;
    }

    internal static string SelectExecutable(string gamePath)
    {
        var executables = Directory
            .GetFiles(gamePath, "*.exe", SearchOption.TopDirectoryOnly)
            .OrderBy(path => path, StringComparer.OrdinalIgnoreCase)
            .ToArray();

        if (executables.Length == 0)
        {
            throw new FileNotFoundException(
                "Não foi encontrado um executável no diretório do jogo.",
                gamePath);
        }

        var folderName = Path.GetFileName(
            gamePath.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar));

        var matchingFolderExecutable = executables.FirstOrDefault(path =>
            string.Equals(
                Path.GetFileNameWithoutExtension(path),
                folderName,
                StringComparison.OrdinalIgnoreCase));

        if (matchingFolderExecutable is not null)
        {
            return matchingFolderExecutable;
        }

        var nonHelperExecutable = executables.FirstOrDefault(path =>
        {
            var fileName = Path.GetFileName(path);
            return !IgnoredExecutablePrefixes.Any(prefix =>
                fileName.StartsWith(prefix, StringComparison.OrdinalIgnoreCase));
        });

        return nonHelperExecutable ?? executables[0];
    }

    private static string? GetSteamPath()
    {
        using var currentUserKey = Registry.CurrentUser.OpenSubKey(@"Software\Valve\Steam");
        var path = currentUserKey?.GetValue("SteamPath")?.ToString();

        if (!string.IsNullOrWhiteSpace(path))
        {
            return NormalizePath(path);
        }

        using var wow64Key = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\WOW6432Node\Valve\Steam");
        path = wow64Key?.GetValue("InstallPath")?.ToString();

        if (!string.IsNullOrWhiteSpace(path))
        {
            return NormalizePath(path);
        }

        using var localMachineKey = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Valve\Steam");
        path = localMachineKey?.GetValue("InstallPath")?.ToString();

        return string.IsNullOrWhiteSpace(path) ? null : NormalizePath(path);
    }

    private static IReadOnlyList<string> GetLibraryPaths(string steamPath)
    {
        var paths = new List<string> { steamPath };
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { steamPath };

        var libraryFoldersFile = Path.Combine(steamPath, "steamapps", "libraryfolders.vdf");

        if (!File.Exists(libraryFoldersFile))
        {
            return paths;
        }

        var vdfContent = File.ReadAllText(libraryFoldersFile);

        foreach (var library in ParseLibraryFolders(vdfContent))
        {
            var normalized = NormalizePath(library);

            if (seen.Add(normalized))
            {
                paths.Add(normalized);
            }
        }

        return paths;
    }

    private static string NormalizePath(string path) =>
        path.Replace('/', Path.DirectorySeparatorChar).Trim();

    [GeneratedRegex("\"installdir\"\\s+\"([^\"]+)\"", RegexOptions.IgnoreCase)]
    private static partial Regex InstallDirRegex();

    [GeneratedRegex("\"path\"\\s+\"([^\"]+)\"", RegexOptions.IgnoreCase)]
    private static partial Regex LibraryPathRegex();
}
