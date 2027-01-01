using Microsoft.Extensions.Logging.Abstractions;
using SteamDropStation.Application.Models;
using SteamDropStation.Infrastructure.Settings;
using Xunit;

namespace SteamDropStation.Tests.Unit.Infrastructure;

public class JsonSavedAppIdStoreTests : IDisposable
{
    private readonly string _tempDir;
    private readonly string _settingsFilePath;
    private readonly JsonSavedAppIdStore _appIdStore;
    private readonly JsonTransformicePathStore _pathStore;

    public JsonSavedAppIdStoreTests()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), $"SteamDropStationSavedAppIds_{Guid.NewGuid():N}");
        _settingsFilePath = Path.Combine(_tempDir, "settings.json");
        _appIdStore = new JsonSavedAppIdStore(
            NullLogger<JsonSavedAppIdStore>.Instance,
            _settingsFilePath);
        _pathStore = new JsonTransformicePathStore(
            NullLogger<JsonTransformicePathStore>.Instance,
            _settingsFilePath);
    }

    [Fact]
    public void Should_Return_Empty_List_When_File_Does_Not_Exist()
    {
        Assert.Empty(_appIdStore.GetAll());
    }

    [Fact]
    public void Should_Save_And_Read_Entries_Preserving_Order_And_Labels()
    {
        var entries = new[]
        {
            new SavedAppIdEntry(440, "Team Fortress 2"),
            new SavedAppIdEntry(730, null),
            new SavedAppIdEntry(570, "Dota 2")
        };

        _appIdStore.SaveAll(entries);
        var loaded = _appIdStore.GetAll();

        Assert.Equal(3, loaded.Count);
        Assert.Equal(440, loaded[0].AppId);
        Assert.Equal("Team Fortress 2", loaded[0].Label);
        Assert.Equal(730, loaded[1].AppId);
        Assert.Null(loaded[1].Label);
        Assert.Equal(570, loaded[2].AppId);
        Assert.Equal("Dota 2", loaded[2].Label);
    }

    [Fact]
    public void Should_Coexist_With_Manual_Transformice_Path_In_Same_Settings_File()
    {
        const string manualPath = @"D:\SteamLibrary\steamapps\common\Transformice";

        _pathStore.SaveManualPath(manualPath);
        _appIdStore.SaveAll([new SavedAppIdEntry(440, "TF2")]);
        _pathStore.SaveManualPath(manualPath);

        Assert.Equal(manualPath, _pathStore.GetManualPath());
        Assert.Single(_appIdStore.GetAll());
        Assert.Equal(440, _appIdStore.GetAll()[0].AppId);
    }

    [Fact]
    public void Should_Return_Empty_List_When_Settings_File_Is_Corrupted()
    {
        Directory.CreateDirectory(_tempDir);
        File.WriteAllText(_settingsFilePath, "{ invalido");

        Assert.Empty(_appIdStore.GetAll());
    }

    public void Dispose()
    {
        if (Directory.Exists(_tempDir))
        {
            Directory.Delete(_tempDir, recursive: true);
        }
    }
}
