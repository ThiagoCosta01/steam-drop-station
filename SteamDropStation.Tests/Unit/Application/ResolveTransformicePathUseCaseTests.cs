using Microsoft.Extensions.Logging.Abstractions;
using SteamDropStation.Application.Interfaces;
using SteamDropStation.Application.UseCases;
using Xunit;

namespace SteamDropStation.Tests.Unit.Application;

public class ResolveTransformicePathUseCaseTests : IDisposable
{
    private readonly string _tempDir;

    public ResolveTransformicePathUseCaseTests()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), $"SteamDropStationResolve_{Guid.NewGuid():N}");
        Directory.CreateDirectory(_tempDir);
    }

    [Fact]
    public void Should_Prefer_Automatic_Path_When_Found()
    {
        const string autoPath = @"C:\Steam\steamapps\common\Transformice";
        var useCase = new ResolveTransformicePathUseCase(
            new FakeInstallService(autoPath),
            new FakePathStore(_tempDir),
            NullLogger<ResolveTransformicePathUseCase>.Instance);

        var result = useCase.Execute();

        Assert.Equal(autoPath, result.Path);
        Assert.False(result.IsManual);
    }

    [Fact]
    public void Should_Use_Manual_Path_When_Automatic_Path_Is_Not_Found_And_Directory_Exists()
    {
        var useCase = new ResolveTransformicePathUseCase(
            new FakeInstallService(null),
            new FakePathStore(_tempDir),
            NullLogger<ResolveTransformicePathUseCase>.Instance);

        var result = useCase.Execute();

        Assert.Equal(_tempDir, result.Path);
        Assert.True(result.IsManual);
    }

    [Fact]
    public void Should_Return_Null_When_Saved_Manual_Path_No_Longer_Exists()
    {
        var missingPath = Path.Combine(_tempDir, "pasta_removida");
        var useCase = new ResolveTransformicePathUseCase(
            new FakeInstallService(null),
            new FakePathStore(missingPath),
            NullLogger<ResolveTransformicePathUseCase>.Instance);

        var result = useCase.Execute();

        Assert.Null(result.Path);
        Assert.False(result.IsManual);
    }

    [Fact]
    public void Should_Return_Null_When_Neither_Automatic_Nor_Manual_Path_Is_Available()
    {
        var useCase = new ResolveTransformicePathUseCase(
            new FakeInstallService(null),
            new FakePathStore(null),
            NullLogger<ResolveTransformicePathUseCase>.Instance);

        var result = useCase.Execute();

        Assert.Null(result.Path);
        Assert.False(result.IsManual);
    }

    public void Dispose()
    {
        if (Directory.Exists(_tempDir))
        {
            Directory.Delete(_tempDir, recursive: true);
        }
    }

    private sealed class FakeInstallService(string? path) : IGameInstallationService
    {
        public bool IsInstalled(int appId) => path is not null;
        public string? GetInstallPath(int appId) => path;
        public bool InstallGame(int appId) => false;
        public void Launch(string gamePath) { }
    }

    private sealed class FakePathStore(string? manualPath) : ITransformicePathStore
    {
        public string? GetManualPath() => manualPath;
        public void SaveManualPath(string path) { }
        public void ClearManualPath() { }
    }
}
