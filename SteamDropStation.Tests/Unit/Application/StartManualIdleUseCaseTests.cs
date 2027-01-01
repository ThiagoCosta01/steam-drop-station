using Microsoft.Extensions.Logging.Abstractions;
using SteamDropStation.Application.Interfaces;
using SteamDropStation.Application.UseCases;
using SteamDropStation.Domain.Constants;
using SteamDropStation.Domain.Enums;
using Xunit;

namespace SteamDropStation.Tests.Unit.Application;

public class StartManualIdleUseCaseTests : IDisposable
{
    private readonly string _tempDir;

    public StartManualIdleUseCaseTests()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), $"SteamDropStationStartIdle_{Guid.NewGuid():N}");
        Directory.CreateDirectory(_tempDir);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-10)]
    public void Should_Return_InvalidAppId_When_TargetAppId_Is_Not_Positive(int invalidAppId)
    {
        var installService = new FakeGameInstallationService();
        var appIdFileService = new FakeSteamAppIdFileService();
        var useCase = CreateUseCase(installService, appIdFileService, new FakePathStore());

        var result = useCase.Execute(invalidAppId);

        Assert.Equal(StartGameResult.InvalidAppId, result);
        Assert.Null(installService.LastInstalledAppId);
        Assert.Null(appIdFileService.LastWrittenAppId);
        Assert.Null(installService.LastLaunchedPath);
    }

    [Fact]
    public void Should_Update_AppId_And_Launch_Transformice_When_Installed()
    {
        const string installPath = @"C:\Steam\steamapps\common\Transformice";
        const int targetAppId = 440;

        var installService = new FakeGameInstallationService { InstallPath = installPath };
        var appIdFileService = new FakeSteamAppIdFileService();
        var useCase = CreateUseCase(installService, appIdFileService, new FakePathStore());

        var result = useCase.Execute(targetAppId);

        Assert.Equal(StartGameResult.Success, result);
        Assert.Equal(SteamConstants.TransformiceAppId, installService.LastQueriedAppId);
        Assert.Equal(installPath, appIdFileService.LastWrittenGamePath);
        Assert.Equal(targetAppId, appIdFileService.LastWrittenAppId);
        Assert.Equal(installPath, installService.LastLaunchedPath);
    }

    [Fact]
    public void Should_Use_Manual_Path_When_Transformice_Is_Not_Auto_Detected()
    {
        const int targetAppId = 730;

        var installService = new FakeGameInstallationService { InstallPath = null };
        var appIdFileService = new FakeSteamAppIdFileService();
        var pathStore = new FakePathStore(_tempDir);
        var useCase = CreateUseCase(installService, appIdFileService, pathStore);

        var result = useCase.Execute(targetAppId);

        Assert.Equal(StartGameResult.Success, result);
        Assert.Null(installService.LastInstalledAppId);
        Assert.Equal(_tempDir, appIdFileService.LastWrittenGamePath);
        Assert.Equal(targetAppId, appIdFileService.LastWrittenAppId);
        Assert.Equal(_tempDir, installService.LastLaunchedPath);
    }

    [Fact]
    public void Should_Return_InstallationRequested_When_Transformice_Is_Not_Installed_And_Request_Succeeds()
    {
        var installService = new FakeGameInstallationService
        {
            InstallPath = null,
            InstallGameResult = true
        };
        var appIdFileService = new FakeSteamAppIdFileService();
        var useCase = CreateUseCase(installService, appIdFileService, new FakePathStore());

        var result = useCase.Execute(730);

        Assert.Equal(StartGameResult.InstallationRequested, result);
        Assert.Equal(SteamConstants.TransformiceAppId, installService.LastInstalledAppId);
        Assert.Null(appIdFileService.LastWrittenAppId);
        Assert.Null(installService.LastLaunchedPath);
    }

    [Fact]
    public void Should_Return_InstallationFailed_When_Transformice_Is_Not_Installed_And_Request_Fails()
    {
        var installService = new FakeGameInstallationService
        {
            InstallPath = null,
            InstallGameResult = false
        };
        var appIdFileService = new FakeSteamAppIdFileService();
        var useCase = CreateUseCase(installService, appIdFileService, new FakePathStore());

        var result = useCase.Execute(730);

        Assert.Equal(StartGameResult.InstallationFailed, result);
        Assert.Null(appIdFileService.LastWrittenAppId);
        Assert.Null(installService.LastLaunchedPath);
    }

    [Fact]
    public void Should_Return_AppIdUpdateFailed_And_Not_Launch_When_Write_Fails()
    {
        var installService = new FakeGameInstallationService { InstallPath = @"C:\Steam\common\Transformice" };
        var appIdFileService = new FakeSteamAppIdFileService
        {
            WriteException = new IOException("Acesso negado")
        };
        var useCase = CreateUseCase(installService, appIdFileService, new FakePathStore());

        var result = useCase.Execute(570);

        Assert.Equal(StartGameResult.AppIdUpdateFailed, result);
        Assert.Null(installService.LastLaunchedPath);
    }

    [Fact]
    public void Should_Return_LaunchFailed_When_Launch_Throws()
    {
        var installService = new FakeGameInstallationService
        {
            InstallPath = @"C:\Steam\common\Transformice",
            LaunchException = new FileNotFoundException("Executável ausente")
        };
        var appIdFileService = new FakeSteamAppIdFileService();
        var useCase = CreateUseCase(installService, appIdFileService, new FakePathStore());

        var result = useCase.Execute(570);

        Assert.Equal(StartGameResult.LaunchFailed, result);
        Assert.Equal(570, appIdFileService.LastWrittenAppId);
    }

    [Fact]
    public void Should_Return_GenericError_When_GetInstallPath_Throws()
    {
        var installService = new FakeGameInstallationService
        {
            GetInstallPathException = new InvalidOperationException("Falha inesperada")
        };
        var appIdFileService = new FakeSteamAppIdFileService();
        var useCase = CreateUseCase(installService, appIdFileService, new FakePathStore());

        var result = useCase.Execute(570);

        Assert.Equal(StartGameResult.GenericError, result);
    }

    public void Dispose()
    {
        if (Directory.Exists(_tempDir))
        {
            Directory.Delete(_tempDir, recursive: true);
        }
    }

    private static StartManualIdleUseCase CreateUseCase(
        IGameInstallationService installService,
        ISteamAppIdFileService appIdFileService,
        ITransformicePathStore pathStore)
    {
        var resolver = new ResolveTransformicePathUseCase(
            installService,
            pathStore,
            NullLogger<ResolveTransformicePathUseCase>.Instance);

        return new StartManualIdleUseCase(
            installService,
            appIdFileService,
            resolver,
            NullLogger<StartManualIdleUseCase>.Instance);
    }

    private sealed class FakeGameInstallationService : IGameInstallationService
    {
        public string? InstallPath { get; set; }
        public bool InstallGameResult { get; set; } = true;
        public Exception? GetInstallPathException { get; set; }
        public Exception? LaunchException { get; set; }

        public int? LastQueriedAppId { get; private set; }
        public int? LastInstalledAppId { get; private set; }
        public string? LastLaunchedPath { get; private set; }

        public bool IsInstalled(int appId) => GetInstallPath(appId) is not null;

        public string? GetInstallPath(int appId)
        {
            LastQueriedAppId = appId;
            if (GetInstallPathException is not null)
            {
                throw GetInstallPathException;
            }

            return InstallPath;
        }

        public bool InstallGame(int appId)
        {
            LastInstalledAppId = appId;
            return InstallGameResult;
        }

        public void Launch(string gamePath)
        {
            if (LaunchException is not null)
            {
                throw LaunchException;
            }

            LastLaunchedPath = gamePath;
        }
    }

    private sealed class FakeSteamAppIdFileService : ISteamAppIdFileService
    {
        public Exception? WriteException { get; set; }
        public string? LastWrittenGamePath { get; private set; }
        public int? LastWrittenAppId { get; private set; }

        public string GetAppIdFilePath(string gamePath) =>
            Path.Combine(gamePath, SteamConstants.SteamAppIdFileName);

        public int? ReadAppId(string gamePath) => LastWrittenAppId;

        public void WriteAppId(string gamePath, int appId)
        {
            if (WriteException is not null)
            {
                throw WriteException;
            }

            LastWrittenGamePath = gamePath;
            LastWrittenAppId = appId;
        }
    }

    private sealed class FakePathStore(string? manualPath = null) : ITransformicePathStore
    {
        public string? GetManualPath() => manualPath;
        public void SaveManualPath(string path) { }
        public void ClearManualPath() { }
    }
}
