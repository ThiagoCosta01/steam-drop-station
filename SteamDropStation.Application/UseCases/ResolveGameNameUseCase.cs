using Microsoft.Extensions.Logging;
using SteamDropStation.Application.Interfaces;

namespace SteamDropStation.Application.UseCases;

public class ResolveGameNameUseCase
{
    private readonly ISteamGameInfoService _steamGameInfoService;
    private readonly ILogger<ResolveGameNameUseCase> _logger;

    public ResolveGameNameUseCase(
        ISteamGameInfoService steamGameInfoService,
        ILogger<ResolveGameNameUseCase> logger)
    {
        _steamGameInfoService = steamGameInfoService;
        _logger = logger;
    }

    public async Task<string?> ExecuteAsync(int appId, CancellationToken cancellationToken = default)
    {
        if (appId <= 0)
        {
            return null;
        }

        try
        {
            return await _steamGameInfoService.GetGameNameAsync(appId, cancellationToken);
        }
        catch (OperationCanceledException)
        {
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Não foi possível consultar o nome do jogo para o AppID {AppId}.", appId);
            return null;
        }
    }
}
