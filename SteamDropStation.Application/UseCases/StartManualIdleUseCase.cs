using Microsoft.Extensions.Logging;
using SteamDropStation.Application.Interfaces;
using SteamDropStation.Domain.Entities;
using SteamDropStation.Domain.Enums;

namespace SteamDropStation.Application.UseCases;

public class StartManualIdleUseCase
{
    private readonly IGameInstallationService _gameInstallationService;
    private readonly ISteamAppIdFileService _steamAppIdFileService;
    private readonly ResolveTransformicePathUseCase _resolveTransformicePathUseCase;
    private readonly ILogger<StartManualIdleUseCase> _logger;

    public StartManualIdleUseCase(
        IGameInstallationService gameInstallationService,
        ISteamAppIdFileService steamAppIdFileService,
        ResolveTransformicePathUseCase resolveTransformicePathUseCase,
        ILogger<StartManualIdleUseCase> logger)
    {
        _gameInstallationService = gameInstallationService;
        _steamAppIdFileService = steamAppIdFileService;
        _resolveTransformicePathUseCase = resolveTransformicePathUseCase;
        _logger = logger;
    }

    public StartGameResult Execute(int targetAppId)
    {
        if (targetAppId <= 0)
        {
            _logger.LogWarning("AppID inválido informado: {TargetAppId}.", targetAppId);
            return StartGameResult.InvalidAppId;
        }

        try
        {
            _logger.LogInformation(
                "Iniciando idle manual via Transformice para o AppID {TargetAppId}.",
                targetAppId);

            var transformice = new TransformiceGame();
            var resolved = _resolveTransformicePathUseCase.Execute();
            var transformicePath = resolved.Path;

            if (transformicePath is null)
            {
                _logger.LogWarning(
                    "Transformice (AppID {AppId}) não encontrado automaticamente nem em caminho manual. Solicitando instalação via Steam.",
                    transformice.AppId);

                var installationStarted = _gameInstallationService.InstallGame(transformice.AppId);

                return installationStarted
                    ? StartGameResult.InstallationRequested
                    : StartGameResult.InstallationFailed;
            }

            transformice.SetInstallationPath(transformicePath);
            _logger.LogInformation(
                "Transformice encontrado em: {TransformicePath} (manual: {IsManual}).",
                transformice.GamePath,
                resolved.IsManual);

            try
            {
                _steamAppIdFileService.WriteAppId(transformicePath, targetAppId);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Erro ao atualizar steam_appid.txt em {TransformicePath} para o AppID {TargetAppId}.",
                    transformicePath,
                    targetAppId);

                return StartGameResult.AppIdUpdateFailed;
            }

            try
            {
                _gameInstallationService.Launch(transformicePath);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Erro ao iniciar o executável do Transformice em {TransformicePath}.",
                    transformicePath);

                return StartGameResult.LaunchFailed;
            }

            _logger.LogInformation(
                "Transformice iniciado com steam_appid.txt configurado para {TargetAppId}.",
                targetAppId);

            return StartGameResult.Success;
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Erro inesperado ao iniciar idle manual para o AppID {TargetAppId}.",
                targetAppId);

            return StartGameResult.GenericError;
        }
    }
}
