using Microsoft.Extensions.Logging.Abstractions;
using SteamDropStation.Application.Interfaces;
using SteamDropStation.Application.UseCases;
using Xunit;

namespace SteamDropStation.Tests.Unit.Application;

public class SaveManualTransformicePathUseCaseTests : IDisposable
{
    private readonly string _tempDir;

    public SaveManualTransformicePathUseCaseTests()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), $"SteamDropStationSavePath_{Guid.NewGuid():N}");
        Directory.CreateDirectory(_tempDir);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Should_Fail_When_Path_Is_Empty(string? invalidPath)
    {
        var store = new FakePathStore();
        var useCase = new SaveManualTransformicePathUseCase(
            store,
            NullLogger<SaveManualTransformicePathUseCase>.Instance);

        var result = useCase.Execute(invalidPath);

        Assert.False(result.Success);
        Assert.Null(store.SavedPath);
    }

    [Fact]
    public void Should_Fail_When_Directory_Does_Not_Exist()
    {
        var store = new FakePathStore();
        var useCase = new SaveManualTransformicePathUseCase(
            store,
            NullLogger<SaveManualTransformicePathUseCase>.Instance);

        var missingDir = Path.Combine(_tempDir, "inexistente");
        var result = useCase.Execute(missingDir);

        Assert.False(result.Success);
        Assert.Null(store.SavedPath);
    }

    [Fact]
    public void Should_Normalize_And_Save_When_Directory_Exists()
    {
        var store = new FakePathStore();
        var useCase = new SaveManualTransformicePathUseCase(
            store,
            NullLogger<SaveManualTransformicePathUseCase>.Instance);

        var result = useCase.Execute($"  {_tempDir}  ");

        Assert.True(result.Success);
        Assert.Equal(Path.GetFullPath(_tempDir), result.NormalizedPath);
        Assert.Equal(Path.GetFullPath(_tempDir), store.SavedPath);
    }

    [Fact]
    public void Should_Clear_Saved_Manual_Path()
    {
        var store = new FakePathStore { SavedPath = _tempDir };
        var useCase = new SaveManualTransformicePathUseCase(
            store,
            NullLogger<SaveManualTransformicePathUseCase>.Instance);

        useCase.Clear();

        Assert.Null(store.SavedPath);
    }

    public void Dispose()
    {
        if (Directory.Exists(_tempDir))
        {
            Directory.Delete(_tempDir, recursive: true);
        }
    }

    private sealed class FakePathStore : ITransformicePathStore
    {
        public string? SavedPath { get; set; }

        public string? GetManualPath() => SavedPath;
        public void SaveManualPath(string path) => SavedPath = path;
        public void ClearManualPath() => SavedPath = null;
    }
}
