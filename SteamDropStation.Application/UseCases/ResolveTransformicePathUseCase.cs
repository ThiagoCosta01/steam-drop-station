using Microsoft.Extensions.Logging;
using SteamDropStation.Application.Interfaces;
using SteamDropStation.Application.Models;
using SteamDropStation.Domain.Constants;

namespace SteamDropStation.Application.UseCases;

public class ResolveTransformicePathUseCase
{
    private readonly IGameInstallationService _gameInstallationService;
    private readonly ITransformicePathStore _pathStore;
    private readonly ILogger<ResolveTransformicePathUseCase> _logger;

    public ResolveTransformicePathUseCase(
        IGameInstallationService gameInstallationService,
        ITransformicePathStore pathStore,
        ILogger<ResolveTransformicePathUseCase> logger)
    {
        _gameInstallationService = gameInstallationService;
        _pathStore = pathStore;
        _logger = logger;
    }

    public TransformicePathResult Execute()
    {
        var autoPath = _gameInstallationService.GetInstallPath(SteamConstants.TransformiceAppId);

        if (!string.IsNullOrWhiteSpace(autoPath))
        {
            return new TransformicePathResult(autoPath, IsManual: false);
        }

        var manualPath = _pathStore.GetManualPath();

        if (string.IsNullOrWhiteSpace(manualPath))
        {
            return new TransformicePathResult(null, IsManual: false);
        }

        if (Directory.Exists(manualPath))
        {
            _logger.LogInformation(
                "Usando caminho manual do Transformice: {ManualPath}.",
                manualPath);

            return new TransformicePathResult(manualPath, IsManual: true);
        }

        _logger.LogWarning(
            "O caminho manual salvo do Transformice não existe mais: {ManualPath}.",
            manualPath);

        return new TransformicePathResult(null, IsManual: false);
    }
}
