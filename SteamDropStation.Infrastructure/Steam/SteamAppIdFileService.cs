using Microsoft.Extensions.Logging;
using SteamDropStation.Application.Interfaces;
using SteamDropStation.Domain.Constants;
using System.Globalization;
using System.Text;

namespace SteamDropStation.Infrastructure.Steam;

public class SteamAppIdFileService : ISteamAppIdFileService
{
    private static readonly UTF8Encoding Utf8NoBom = new(encoderShouldEmitUTF8Identifier: false);

    private readonly ILogger<SteamAppIdFileService> _logger;

    public SteamAppIdFileService(ILogger<SteamAppIdFileService> logger)
    {
        _logger = logger;
    }

    public string GetAppIdFilePath(string gamePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(gamePath);

        if (Directory.Exists(gamePath))
        {
            var existingFile = Directory
                .EnumerateFiles(gamePath, "*", SearchOption.TopDirectoryOnly)
                .FirstOrDefault(path => string.Equals(
                    Path.GetFileName(path),
                    SteamConstants.SteamAppIdFileName,
                    StringComparison.OrdinalIgnoreCase));

            if (existingFile is not null)
            {
                return existingFile;
            }
        }

        return Path.Combine(gamePath, SteamConstants.SteamAppIdFileName);
    }

    public int? ReadAppId(string gamePath)
    {
        var filePath = GetAppIdFilePath(gamePath);

        if (!File.Exists(filePath))
        {
            return null;
        }

        var content = File.ReadAllText(filePath).Trim();

        if (int.TryParse(content, NumberStyles.Integer, CultureInfo.InvariantCulture, out var appId) && appId > 0)
        {
            return appId;
        }

        _logger.LogWarning(
            "Conteúdo inválido em {FilePath}: '{Content}'.",
            filePath,
            content);

        return null;
    }

    public void WriteAppId(string gamePath, int appId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(gamePath);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(appId);

        if (!Directory.Exists(gamePath))
        {
            throw new DirectoryNotFoundException(
                $"Diretório de instalação do jogo não encontrado: {gamePath}");
        }

        var filePath = GetAppIdFilePath(gamePath);

        File.WriteAllText(
            filePath,
            appId.ToString(CultureInfo.InvariantCulture),
            Utf8NoBom);

        _logger.LogInformation(
            "Arquivo {FilePath} atualizado com o AppID {AppId}.",
            filePath,
            appId);
    }
}
