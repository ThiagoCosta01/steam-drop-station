using Microsoft.Extensions.Logging;
using SteamDropStation.Application.Interfaces;
using System.Collections.Concurrent;
using System.Globalization;
using System.Text.Json;

namespace SteamDropStation.Infrastructure.Steam;

public class SteamStoreGameInfoService : ISteamGameInfoService
{
    private const string AppDetailsBaseUrl = "https://store.steampowered.com/api/appdetails";

    private readonly HttpClient _httpClient;
    private readonly ILogger<SteamStoreGameInfoService> _logger;
    private readonly ConcurrentDictionary<int, string> _nameCache = new();

    public SteamStoreGameInfoService(
        HttpClient httpClient,
        ILogger<SteamStoreGameInfoService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<string?> GetGameNameAsync(int appId, CancellationToken cancellationToken = default)
    {
        if (appId <= 0)
        {
            return null;
        }

        if (_nameCache.TryGetValue(appId, out var cachedName))
        {
            return cachedName;
        }

        var requestUrl = $"{AppDetailsBaseUrl}?appids={appId.ToString(CultureInfo.InvariantCulture)}&filters=basic";

        try
        {
            using var response = await _httpClient.GetAsync(requestUrl, cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning(
                    "Steam Store API retornou status {StatusCode} ao consultar o AppID {AppId}.",
                    (int)response.StatusCode,
                    appId);

                return null;
            }

            var json = await response.Content.ReadAsStringAsync(cancellationToken);
            var gameName = ParseGameName(json, appId);

            if (!string.IsNullOrWhiteSpace(gameName))
            {
                _nameCache[appId] = gameName;
                _logger.LogInformation(
                    "Nome obtido da Steam Store para AppID {AppId}: {GameName}.",
                    appId,
                    gameName);
            }

            return gameName;
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(
                ex,
                "Erro ao consultar Steam Store API para o AppID {AppId}.",
                appId);

            return null;
        }
    }

    internal static string? ParseGameName(string json, int appId)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return null;
        }

        try
        {
            using var document = JsonDocument.Parse(json);
            var key = appId.ToString(CultureInfo.InvariantCulture);

            if (!document.RootElement.TryGetProperty(key, out var appEntry))
            {
                return null;
            }

            if (!appEntry.TryGetProperty("success", out var successElement) ||
                successElement.ValueKind != JsonValueKind.True)
            {
                return null;
            }

            if (!appEntry.TryGetProperty("data", out var dataElement) ||
                dataElement.ValueKind != JsonValueKind.Object)
            {
                return null;
            }

            if (!dataElement.TryGetProperty("name", out var nameElement) ||
                nameElement.ValueKind != JsonValueKind.String)
            {
                return null;
            }

            var name = nameElement.GetString()?.Trim();
            return string.IsNullOrWhiteSpace(name) ? null : name;
        }
        catch (JsonException)
        {
            return null;
        }
    }
}
