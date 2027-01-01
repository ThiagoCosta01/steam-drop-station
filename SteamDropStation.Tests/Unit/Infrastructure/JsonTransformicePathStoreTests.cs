using Microsoft.Extensions.Logging.Abstractions;
using SteamDropStation.Infrastructure.Settings;
using Xunit;

namespace SteamDropStation.Tests.Unit.Infrastructure;

public class JsonTransformicePathStoreTests : IDisposable
{
    private readonly string _tempDir;
    private readonly string _settingsFilePath;
    private readonly JsonTransformicePathStore _store;

    public JsonTransformicePathStoreTests()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), $"SteamDropStationSettings_{Guid.NewGuid():N}");
        _settingsFilePath = Path.Combine(_tempDir, "settings.json");
        _store = new JsonTransformicePathStore(
            NullLogger<JsonTransformicePathStore>.Instance,
            _settingsFilePath);
    }

    [Fact]
    public void Should_Return_Null_When_Settings_File_Does_Not_Exist()
    {
        Assert.Null(_store.GetManualPath());
    }

    [Fact]
    public void Should_Save_Read_And_Clear_Manual_Path()
    {
        const string path = @"D:\SteamLibrary\steamapps\common\Transformice";

        _store.SaveManualPath(path);
        Assert.Equal(path, _store.GetManualPath());

        _store.ClearManualPath();
        Assert.Null(_store.GetManualPath());
    }

    [Fact]
    public void Should_Return_Null_When_Settings_File_Is_Corrupted()
    {
        Directory.CreateDirectory(_tempDir);
        File.WriteAllText(_settingsFilePath, "{ json invalido");

        Assert.Null(_store.GetManualPath());
    }

    public void Dispose()
    {
        if (Directory.Exists(_tempDir))
        {
            Directory.Delete(_tempDir, recursive: true);
        }
    }
}
