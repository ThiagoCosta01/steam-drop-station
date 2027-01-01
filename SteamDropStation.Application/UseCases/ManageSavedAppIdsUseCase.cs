using Microsoft.Extensions.Logging;
using SteamDropStation.Application.Interfaces;
using SteamDropStation.Application.Models;

namespace SteamDropStation.Application.UseCases;

public class ManageSavedAppIdsUseCase
{
    private readonly ISavedAppIdStore _savedAppIdStore;
    private readonly ILogger<ManageSavedAppIdsUseCase> _logger;

    public ManageSavedAppIdsUseCase(
        ISavedAppIdStore savedAppIdStore,
        ILogger<ManageSavedAppIdsUseCase> logger)
    {
        _savedAppIdStore = savedAppIdStore;
        _logger = logger;
    }

    public IReadOnlyList<SavedAppIdEntry> GetAll()
    {
        try
        {
            return _savedAppIdStore.GetAll();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao carregar a lista de AppIDs salvos.");
            return [];
        }
    }

    public SaveAppIdResult Add(int appId, string? label = null)
    {
        if (appId <= 0)
        {
            return new SaveAppIdResult(
                Success: false,
                ErrorMessage: "Informe um AppID numérico válido (maior que zero).");
        }

        try
        {
            var current = _savedAppIdStore.GetAll().ToList();

            if (current.Any(entry => entry.AppId == appId))
            {
                return new SaveAppIdResult(
                    Success: false,
                    ErrorMessage: $"O AppID {appId} já está na lista.");
            }

            var normalizedLabel = string.IsNullOrWhiteSpace(label)
                ? null
                : label.Trim();

            var newEntry = new SavedAppIdEntry(appId, normalizedLabel);
            current.Add(newEntry);
            _savedAppIdStore.SaveAll(current);

            _logger.LogInformation(
                "AppID {AppId} adicionado à lista salva (apelido: {Label}).",
                appId,
                normalizedLabel ?? "sem apelido");

            return new SaveAppIdResult(Success: true, Entry: newEntry);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao adicionar AppID {AppId} à lista salva.", appId);
            return new SaveAppIdResult(
                Success: false,
                ErrorMessage: "Não foi possível salvar o AppID nas configurações.");
        }
    }

    public bool Remove(int appId)
    {
        try
        {
            var current = _savedAppIdStore.GetAll().ToList();
            var removedCount = current.RemoveAll(entry => entry.AppId == appId);

            if (removedCount == 0)
            {
                return false;
            }

            _savedAppIdStore.SaveAll(current);
            _logger.LogInformation("AppID {AppId} removido da lista salva.", appId);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao remover AppID {AppId} da lista salva.", appId);
            return false;
        }
    }

    public bool UpdateLabel(int appId, string label)
    {
        if (appId <= 0 || string.IsNullOrWhiteSpace(label))
        {
            return false;
        }

        try
        {
            var current = _savedAppIdStore.GetAll().ToList();
            var index = current.FindIndex(entry => entry.AppId == appId);

            if (index < 0)
            {
                return false;
            }

            var normalizedLabel = label.Trim();

            if (string.Equals(current[index].Label, normalizedLabel, StringComparison.Ordinal))
            {
                return true;
            }

            current[index] = current[index] with { Label = normalizedLabel };
            _savedAppIdStore.SaveAll(current);

            _logger.LogInformation(
                "Nome do AppID {AppId} atualizado para '{Label}'.",
                appId,
                normalizedLabel);

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao atualizar apelido do AppID {AppId}.", appId);
            return false;
        }
    }
}
