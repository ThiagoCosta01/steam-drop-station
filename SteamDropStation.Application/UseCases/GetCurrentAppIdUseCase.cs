using Microsoft.Extensions.Logging;
using SteamDropStation.Application.Interfaces;

namespace SteamDropStation.Application.UseCases;

public class GetCurrentAppIdUseCase
{
    private readonly ResolveTransformicePathUseCase _resolveTransformicePathUseCase;
    private readonly ISteamAppIdFileService _steamAppIdFileService;
    private readonly ILogger<GetCurrentAppIdUseCase> _logger;

    public GetCurrentAppIdUseCase(
        ResolveTransformicePathUseCase resolveTransformicePathUseCase,
        ISteamAppIdFileService steamAppIdFileService,
        ILogger<GetCurrentAppIdUseCase> logger)
    {
        _resolveTransformicePathUseCase = resolveTransformicePathUseCase;
        _steamAppIdFileService = steamAppIdFileService;
        _logger = logger;
    }

    public int? Execute()
    {
        try
        {
            var resolved = _resolveTransformicePathUseCase.Execute();

            if (resolved.Path is null)
            {
                return null;
            }

            return _steamAppIdFileService.ReadAppId(resolved.Path);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao ler o AppID atual do steam_appid.txt.");
            return null;
        }
    }
}
