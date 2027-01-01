using Microsoft.Extensions.Logging.Abstractions;
using SteamDropStation.Application.Interfaces;
using SteamDropStation.Application.UseCases;
using SteamDropStation.Domain.Constants;
using Xunit;

namespace SteamDropStation.Tests.Unit.Application;

public class GetCurrentAppIdUseCaseTests : IDisposable
{
    private readonly string _tempDir;

    public GetCurrentAppIdUseCaseTests()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), $"SteamDropStationCurrentAppId_{Guid.NewGuid():N}");
        Directory.CreateDirectory(_tempDir);
    }

    [Fact]
    public void Should_Return_Null_When_Transformice_Is_Not_Installed()
    {
        var resolver = new ResolveTransformicePathUseCase(
            new FakeInstallService(null),
            new FakePathStore(null),
            NullLogger<ResolveTransformicePathUseCase>.Instance);

        var useCase = new GetCurrentAppIdUseCase(
            resolver,
            new FakeAppIdService(440),
            NullLogger<GetCurrentAppIdUseCase>.Instance);

        var result = useCase.Execute();

        Assert.Null(result);
    }

    [Fact]
    public void Should_Return_Current_AppId_When_Transformice_Is_Installed()
    {
        var resolver = new ResolveTransformicePathUseCase(
            new FakeInstallService(@"C:\Steam\common\Transformice"),
            new FakePathStore(null),
            NullLogger<ResolveTransformicePathUseCase>.Instance);

        var useCase = new GetCurrentAppIdUseCase(
            resolver,
            new FakeAppIdService(730),
            NullLogger<GetCurrentAppIdUseCase>.Instance);

        var result = useCase.Execute();

        Assert.Equal(730, result);
    }

    [Fact]
    public void Should_Read_AppId_From_Manual_Path_When_Auto_Detection_Fails()
    {
        var resolver = new ResolveTransformicePathUseCase(
            new FakeInstallService(null),
            new FakePathStore(_tempDir),
            NullLogger<ResolveTransformicePathUseCase>.Instance);

        var useCase = new GetCurrentAppIdUseCase(
            resolver,
            new FakeAppIdService(570),
            NullLogger<GetCurrentAppIdUseCase>.Instance);

        var result = useCase.Execute();

        Assert.Equal(570, result);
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

    private sealed class FakeAppIdService(int? storedAppId) : ISteamAppIdFileService
    {
        public string GetAppIdFilePath(string gamePath) =>
            Path.Combine(gamePath, SteamConstants.SteamAppIdFileName);

        public int? ReadAppId(string gamePath) => storedAppId;

        public void WriteAppId(string gamePath, int appId) { }
    }

    private sealed class FakePathStore(string? manualPath) : ITransformicePathStore
    {
        public string? GetManualPath() => manualPath;
        public void SaveManualPath(string path) { }
        public void ClearManualPath() { }
    }
}
