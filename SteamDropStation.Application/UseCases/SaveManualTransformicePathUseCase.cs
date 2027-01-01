using Microsoft.Extensions.Logging;
using SteamDropStation.Application.Interfaces;
using SteamDropStation.Application.Models;

namespace SteamDropStation.Application.UseCases;

public class SaveManualTransformicePathUseCase
{
    private readonly ITransformicePathStore _pathStore;
    private readonly ILogger<SaveManualTransformicePathUseCase> _logger;

    public SaveManualTransformicePathUseCase(
        ITransformicePathStore pathStore,
        ILogger<SaveManualTransformicePathUseCase> logger)
    {
        _pathStore = pathStore;
        _logger = logger;
    }

    public SavePathResult Execute(string? path)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            return new SavePathResult(
                Success: false,
                ErrorMessage: "Informe o caminho da pasta de instalação do Transformice.");
        }

        string normalizedPath;

        try
        {
            normalizedPath = Path.GetFullPath(path.Trim());
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Caminho inválido informado: {Path}.", path);
            return new SavePathResult(
                Success: false,
                ErrorMessage: "O caminho informado não é válido.");
        }

        if (!Directory.Exists(normalizedPath))
        {
            return new SavePathResult(
                Success: false,
                ErrorMessage: $"Diretório não encontrado: {normalizedPath}");
        }

        try
        {
            _pathStore.SaveManualPath(normalizedPath);

            _logger.LogInformation(
                "Caminho manual do Transformice salvo: {NormalizedPath}.",
                normalizedPath);

            return new SavePathResult(
                Success: true,
                NormalizedPath: normalizedPath);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Erro ao salvar caminho manual do Transformice: {NormalizedPath}.",
                normalizedPath);

            return new SavePathResult(
                Success: false,
                ErrorMessage: "Não foi possível salvar o caminho manual nas configurações.");
        }
    }

    public void Clear()
    {
        try
        {
            _pathStore.ClearManualPath();
            _logger.LogInformation("Caminho manual do Transformice removido.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao remover caminho manual do Transformice.");
        }
    }
}
