using Microsoft.Extensions.Logging.Abstractions;
using SteamDropStation.Infrastructure.Steam;
using Xunit;

namespace SteamDropStation.Tests.Unit.Infrastructure;

public class SteamServiceParsingTests
{
    [Fact]
    public void Should_Parse_InstallDir_From_AppManifest()
    {
        const string manifest = """
            "AppState"
            {
                "appid"         "335240"
                "name"          "Transformice"
                "installdir"    "Transformice"
            }
            """;

        var installDir = SteamService.ParseInstallDir(manifest);

        Assert.Equal("Transformice", installDir);
    }

    [Fact]
    public void Should_Parse_Multiple_Steam_Library_Paths_From_LibraryFolders_Vdf()
    {
        const string vdf = """
            "libraryfolders"
            {
                "0"
                {
                    "path"      "C:\\Program Files (x86)\\Steam"
                }
                "1"
                {
                    "path"      "D:\\SteamLibrary"
                }
                "2"
                {
                    "path"      "d:\\steamlibrary"
                }
            }
            """;

        var libraries = SteamService.ParseLibraryFolders(vdf);

        Assert.Equal(2, libraries.Count);
        Assert.Equal(@"C:\Program Files (x86)\Steam", libraries[0]);
        Assert.Equal(@"D:\SteamLibrary", libraries[1]);
    }

    [Fact]
    public void Should_Prefer_Executable_Matching_Folder_Name_And_Skip_Helpers()
    {
        var tempRoot = Path.Combine(Path.GetTempPath(), $"SteamDropStationExeTests_{Guid.NewGuid():N}");
        var gameDir = Path.Combine(tempRoot, "Transformice");

        try
        {
            Directory.CreateDirectory(gameDir);
            File.WriteAllText(Path.Combine(gameDir, "CrashHandler.exe"), string.Empty);
            File.WriteAllText(Path.Combine(gameDir, "Uninstall.exe"), string.Empty);
            var expectedExe = Path.Combine(gameDir, "Transformice.exe");
            File.WriteAllText(expectedExe, string.Empty);

            var selected = SteamService.SelectExecutable(gameDir);

            Assert.Equal(expectedExe, selected);
        }
        finally
        {
            if (Directory.Exists(tempRoot))
            {
                Directory.Delete(tempRoot, recursive: true);
            }
        }
    }

    [Fact]
    public void Should_Throw_FileNotFoundException_When_No_Executable_Exists()
    {
        var tempDir = Path.Combine(Path.GetTempPath(), $"SteamDropStationNoExeTests_{Guid.NewGuid():N}");

        try
        {
            Directory.CreateDirectory(tempDir);

            Assert.Throws<FileNotFoundException>(() => SteamService.SelectExecutable(tempDir));
        }
        finally
        {
            if (Directory.Exists(tempDir))
            {
                Directory.Delete(tempDir, recursive: true);
            }
        }
    }

    [Theory]
    [InlineData(@"C:\Steam\steamapps\common\Transformice\Transformice.exe", "Transformice")]
    [InlineData(@"D:\Games\MyGame.EXE", "MyGame")]
    public void Should_Extract_Process_Name_From_Executable_Path(string executablePath, string expectedName)
    {
        Assert.Equal(expectedName, SteamService.GetProcessName(executablePath));
    }

    [Fact]
    public void Should_Not_Throw_When_Closing_Non_Running_Or_Blank_Process_Name()
    {
        var service = new SteamService(NullLogger<SteamService>.Instance);

        var exceptionBlank = Record.Exception(() => service.CloseRunningProcesses("   "));
        var exceptionMissing = Record.Exception(() =>
            service.CloseRunningProcesses($"SteamDropStation_Inexistente_{Guid.NewGuid():N}"));

        Assert.Null(exceptionBlank);
        Assert.Null(exceptionMissing);
    }
}
