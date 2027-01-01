using Microsoft.Extensions.Logging.Abstractions;
using SteamDropStation.Infrastructure.Steam;
using Xunit;

namespace SteamDropStation.Tests.Unit.Infrastructure;

public class SteamAppIdFileServiceTests : IDisposable
{
    private readonly string _tempDir;
    private readonly SteamAppIdFileService _service;

    public SteamAppIdFileServiceTests()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), $"SteamDropStationTests_{Guid.NewGuid():N}");
        Directory.CreateDirectory(_tempDir);
        _service = new SteamAppIdFileService(NullLogger<SteamAppIdFileService>.Instance);
    }

    [Fact]
    public void Should_Write_Without_Bom_And_Read_AppId()
    {
        _service.WriteAppId(_tempDir, 440);

        var filePath = _service.GetAppIdFilePath(_tempDir);
        var bytes = File.ReadAllBytes(filePath);

        Assert.False(bytes.Length >= 3 && bytes[0] == 0xEF && bytes[1] == 0xBB && bytes[2] == 0xBF);
        Assert.Equal("440", File.ReadAllText(filePath));
        Assert.Equal(440, _service.ReadAppId(_tempDir));
    }

    [Fact]
    public void Should_Preserve_Existing_File_Casing_When_Updating()
    {
        var existingPath = Path.Combine(_tempDir, "Steam_appid.txt");
        File.WriteAllText(existingPath, "335240");

        _service.WriteAppId(_tempDir, 730);

        var resolvedPath = _service.GetAppIdFilePath(_tempDir);
        Assert.Equal("Steam_appid.txt", Path.GetFileName(resolvedPath));
        Assert.Equal(730, _service.ReadAppId(_tempDir));
    }

    [Fact]
    public void Should_Return_Null_When_File_Does_Not_Exist_Or_Content_Is_Invalid()
    {
        Assert.Null(_service.ReadAppId(_tempDir));

        File.WriteAllText(Path.Combine(_tempDir, "steam_appid.txt"), "abc");
        Assert.Null(_service.ReadAppId(_tempDir));

        File.WriteAllText(Path.Combine(_tempDir, "steam_appid.txt"), "-5");
        Assert.Null(_service.ReadAppId(_tempDir));
    }

    [Fact]
    public void Should_Throw_When_Directory_Does_Not_Exist_Or_AppId_Is_Invalid()
    {
        var missingDir = Path.Combine(_tempDir, "nao_existe");

        Assert.Throws<DirectoryNotFoundException>(() => _service.WriteAppId(missingDir, 440));
        Assert.Throws<ArgumentOutOfRangeException>(() => _service.WriteAppId(_tempDir, 0));
    }

    public void Dispose()
    {
        if (Directory.Exists(_tempDir))
        {
            Directory.Delete(_tempDir, recursive: true);
        }
    }
}
