using SteamDropStation.Application.UseCases;
using SteamDropStation.Domain.Constants;
using SteamDropStation.Domain.Enums;
using SteamDropStation.WPF.Commands;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace SteamDropStation.WPF.ViewModels;

public class ManualViewModel : INotifyPropertyChanged
{
    private const string DefaultAppIdSubtitle = "Em steam_appid.txt";

    private readonly StartManualIdleUseCase _startManualIdleUseCase;
    private readonly GetCurrentAppIdUseCase _getCurrentAppIdUseCase;
    private readonly ResolveTransformicePathUseCase _resolveTransformicePathUseCase;
    private readonly SaveManualTransformicePathUseCase _saveManualTransformicePathUseCase;
    private readonly ManageSavedAppIdsUseCase _manageSavedAppIdsUseCase;
    private readonly ResolveGameNameUseCase _resolveGameNameUseCase;
    private readonly RelayCommand _startIdleCommand;
    private readonly RelayCommand _addToListCommand;
    private readonly RelayCommand _saveManualPathCommand;

    private CancellationTokenSource? _gameNameLookupCts;
    private int? _lastResolvedAppId;
    private string? _lastResolvedGameName;

    private string _appId = string.Empty;
    private string _newAppIdLabel = string.Empty;
    private string _detectedGameName = string.Empty;
    private string _detectedGameTone = "Info";
    private bool _hasDetectedGameInfo;
    private string _statusMessage = "Aguardando...";
    private string _statusTone = "Info";
    private string _statusBadgeText = "Pronto";
    private string _currentAppIdText = "Não encontrado";
    private string _currentAppIdDisplay = "—";
    private string _currentAppIdSubtitle = DefaultAppIdSubtitle;
    private int? _currentAppIdValue;
    private string _transformicePathText = "Verificando...";
    private string _transformiceResolvedPath = "Não encontrada";
    private string _pathOriginLabel = "Pendente";
    private string _manualTransformicePath = string.Empty;
    private bool _showManualPathEditor;
    private bool _isManualPathConfigured;
    private bool _isTransformicePathFound;

    public event PropertyChangedEventHandler? PropertyChanged;

    public ObservableCollection<SavedAppIdItemViewModel> SavedAppIds { get; } = [];

    public bool HasSavedAppIds => SavedAppIds.Count > 0;
    public bool IsSavedAppIdsEmpty => SavedAppIds.Count == 0;

    public ICommand StartIdleCommand => _startIdleCommand;
    public ICommand AddToListCommand => _addToListCommand;
    public ICommand PlaySavedAppIdCommand { get; }
    public ICommand RemoveSavedAppIdCommand { get; }
    public ICommand SaveManualPathCommand => _saveManualPathCommand;
    public ICommand ClearManualPathCommand { get; }
    public ICommand ToggleManualPathEditorCommand { get; }

    public string TransformiceHostAppId =>
        SteamConstants.TransformiceAppId.ToString(CultureInfo.InvariantCulture);

    public string AppId
    {
        get => _appId;
        set
        {
            if (_appId == value)
            {
                return;
            }

            _appId = value;
            OnPropertyChanged();
            _startIdleCommand.RaiseCanExecuteChanged();
            _addToListCommand.RaiseCanExecuteChanged();
            QueueGameNameLookup();
        }
    }

    public string NewAppIdLabel
    {
        get => _newAppIdLabel;
        set
        {
            if (_newAppIdLabel == value)
            {
                return;
            }

            _newAppIdLabel = value;
            OnPropertyChanged();
        }
    }

    public string DetectedGameName
    {
        get => _detectedGameName;
        private set
        {
            if (_detectedGameName == value)
            {
                return;
            }

            _detectedGameName = value;
            OnPropertyChanged();
        }
    }

    public string DetectedGameTone
    {
        get => _detectedGameTone;
        private set
        {
            if (_detectedGameTone == value)
            {
                return;
            }

            _detectedGameTone = value;
            OnPropertyChanged();
        }
    }

    public bool HasDetectedGameInfo
    {
        get => _hasDetectedGameInfo;
        private set
        {
            if (_hasDetectedGameInfo == value)
            {
                return;
            }

            _hasDetectedGameInfo = value;
            OnPropertyChanged();
        }
    }

    public string StatusMessage
    {
        get => _statusMessage;
        private set
        {
            if (_statusMessage == value)
            {
                return;
            }

            _statusMessage = value;
            OnPropertyChanged();
        }
    }

    public string StatusTone
    {
        get => _statusTone;
        private set
        {
            if (_statusTone == value)
            {
                return;
            }

            _statusTone = value;
            OnPropertyChanged();
        }
    }

    public string StatusBadgeText
    {
        get => _statusBadgeText;
        private set
        {
            if (_statusBadgeText == value)
            {
                return;
            }

            _statusBadgeText = value;
            OnPropertyChanged();
        }
    }

    public string CurrentAppIdText
    {
        get => _currentAppIdText;
        private set
        {
            if (_currentAppIdText == value)
            {
                return;
            }

            _currentAppIdText = value;
            OnPropertyChanged();
        }
    }

    public string CurrentAppIdDisplay
    {
        get => _currentAppIdDisplay;
        private set
        {
            if (_currentAppIdDisplay == value)
            {
                return;
            }

            _currentAppIdDisplay = value;
            OnPropertyChanged();
        }
    }

    public string CurrentAppIdSubtitle
    {
        get => _currentAppIdSubtitle;
        private set
        {
            if (_currentAppIdSubtitle == value)
            {
                return;
            }

            _currentAppIdSubtitle = value;
            OnPropertyChanged();
        }
    }

    public string TransformicePathText
    {
        get => _transformicePathText;
        private set
        {
            if (_transformicePathText == value)
            {
                return;
            }

            _transformicePathText = value;
            OnPropertyChanged();
        }
    }

    public string TransformiceResolvedPath
    {
        get => _transformiceResolvedPath;
        private set
        {
            if (_transformiceResolvedPath == value)
            {
                return;
            }

            _transformiceResolvedPath = value;
            OnPropertyChanged();
        }
    }

    public string PathOriginLabel
    {
        get => _pathOriginLabel;
        private set
        {
            if (_pathOriginLabel == value)
            {
                return;
            }

            _pathOriginLabel = value;
            OnPropertyChanged();
        }
    }

    public string ManualTransformicePath
    {
        get => _manualTransformicePath;
        set
        {
            if (_manualTransformicePath == value)
            {
                return;
            }

            _manualTransformicePath = value;
            OnPropertyChanged();
            _saveManualPathCommand.RaiseCanExecuteChanged();
        }
    }

    public bool ShowManualPathEditor
    {
        get => _showManualPathEditor;
        set
        {
            if (_showManualPathEditor == value)
            {
                return;
            }

            _showManualPathEditor = value;
            OnPropertyChanged();
        }
    }

    public bool IsManualPathConfigured
    {
        get => _isManualPathConfigured;
        private set
        {
            if (_isManualPathConfigured == value)
            {
                return;
            }

            _isManualPathConfigured = value;
            OnPropertyChanged();
        }
    }

    public bool IsTransformicePathFound
    {
        get => _isTransformicePathFound;
        private set
        {
            if (_isTransformicePathFound == value)
            {
                return;
            }

            _isTransformicePathFound = value;
            OnPropertyChanged();
        }
    }

    public ManualViewModel(
        StartManualIdleUseCase startManualIdleUseCase,
        GetCurrentAppIdUseCase getCurrentAppIdUseCase,
        ResolveTransformicePathUseCase resolveTransformicePathUseCase,
        SaveManualTransformicePathUseCase saveManualTransformicePathUseCase,
        ManageSavedAppIdsUseCase manageSavedAppIdsUseCase,
        ResolveGameNameUseCase resolveGameNameUseCase)
    {
        _startManualIdleUseCase = startManualIdleUseCase;
        _getCurrentAppIdUseCase = getCurrentAppIdUseCase;
        _resolveTransformicePathUseCase = resolveTransformicePathUseCase;
        _saveManualTransformicePathUseCase = saveManualTransformicePathUseCase;
        _manageSavedAppIdsUseCase = manageSavedAppIdsUseCase;
        _resolveGameNameUseCase = resolveGameNameUseCase;

        _startIdleCommand = new RelayCommand(StartIdle, CanStartIdle);
        _addToListCommand = new RelayCommand(AddCurrentAppIdToList, CanStartIdle);
        PlaySavedAppIdCommand = new RelayCommand<SavedAppIdItemViewModel>(PlaySavedAppId);
        RemoveSavedAppIdCommand = new RelayCommand<SavedAppIdItemViewModel>(RemoveSavedAppId);
        _saveManualPathCommand = new RelayCommand(SaveManualPath, CanSaveManualPath);
        ClearManualPathCommand = new RelayCommand(ClearManualPath);
        ToggleManualPathEditorCommand = new RelayCommand(() => ShowManualPathEditor = !ShowManualPathEditor);

        SavedAppIds.CollectionChanged += (_, _) =>
        {
            OnPropertyChanged(nameof(HasSavedAppIds));
            OnPropertyChanged(nameof(IsSavedAppIdsEmpty));
        };

        RefreshTransformiceState(prefillAppId: true);
        LoadSavedAppIds();
    }

    public void StartIdle()
    {
        if (!TryParseAppId(out var targetAppId))
        {
            SetStatus("Informe um AppID numérico válido (maior que zero).", "Warning", "Inválido");
            return;
        }

        SetStatus($"Atualizando steam_appid.txt para {targetAppId} e iniciando Transformice...", "Info", "Executando");

        var result = _startManualIdleUseCase.Execute(targetAppId);
        var (message, tone, badge) = MapResultToFeedback(result, targetAppId);
        SetStatus(message, tone, badge);

        if (result == StartGameResult.Success)
        {
            var formatted = targetAppId.ToString(CultureInfo.InvariantCulture);
            _currentAppIdValue = targetAppId;
            CurrentAppIdText = formatted;
            CurrentAppIdDisplay = formatted;
            SyncActiveSavedAppId();
            _ = UpdateCurrentAppIdGameNameAsync(targetAppId);
        }
        else if (result is StartGameResult.InstallationRequested or StartGameResult.GamePathNotFound)
        {
            ShowManualPathEditor = true;
        }
    }

    public void AddCurrentAppIdToList()
    {
        if (!TryParseAppId(out var targetAppId))
        {
            SetStatus("Informe um AppID numérico válido (maior que zero) para adicionar à lista.", "Warning", "Inválido");
            return;
        }

        var labelToSave = NewAppIdLabel;

        if (string.IsNullOrWhiteSpace(labelToSave) &&
            _lastResolvedAppId == targetAppId &&
            !string.IsNullOrWhiteSpace(_lastResolvedGameName))
        {
            labelToSave = _lastResolvedGameName;
        }

        var result = _manageSavedAppIdsUseCase.Add(targetAppId, labelToSave);

        if (!result.Success || result.Entry is null)
        {
            SetStatus(
                result.ErrorMessage ?? "Não foi possível adicionar o AppID à lista.",
                "Warning",
                "Aviso");
            return;
        }

        var item = new SavedAppIdItemViewModel(
            result.Entry.AppId,
            result.Entry.Label,
            isActive: _currentAppIdValue == result.Entry.AppId);

        SavedAppIds.Add(item);
        NewAppIdLabel = string.Empty;

        SetStatus(
            $"'{item.DisplayTitle}' (AppID {item.AppIdText}) adicionado à lista de troca rápida.",
            "Success",
            "Salvo");

        if (string.IsNullOrWhiteSpace(item.Label))
        {
            _ = ResolveAndPersistItemLabelAsync(item);
        }
    }

    public void PlaySavedAppId(SavedAppIdItemViewModel? item)
    {
        if (item is null)
        {
            return;
        }

        AppId = item.AppIdText;
        StartIdle();
    }

    public void RemoveSavedAppId(SavedAppIdItemViewModel? item)
    {
        if (item is null)
        {
            return;
        }

        if (!_manageSavedAppIdsUseCase.Remove(item.AppId))
        {
            SetStatus($"Não foi possível remover o AppID {item.AppIdText} da lista.", "Error", "Erro");
            return;
        }

        SavedAppIds.Remove(item);
        SetStatus($"'{item.DisplayTitle}' removido da lista.", "Info", "Pronto");
    }

    public void SaveManualPath()
    {
        var result = _saveManualTransformicePathUseCase.Execute(ManualTransformicePath);

        if (!result.Success)
        {
            SetStatus(
                result.ErrorMessage ?? "Não foi possível salvar o caminho manual.",
                "Error",
                "Erro");
            return;
        }

        ManualTransformicePath = result.NormalizedPath ?? ManualTransformicePath;
        RefreshTransformiceState(prefillAppId: string.IsNullOrWhiteSpace(AppId));
        SetStatus($"Caminho manual do Transformice salvo: {result.NormalizedPath}", "Success", "Pronto");
    }

    public void ClearManualPath()
    {
        _saveManualTransformicePathUseCase.Clear();
        ManualTransformicePath = string.Empty;
        RefreshTransformiceState(prefillAppId: false);
        SetStatus("Caminho manual removido. Usando detecção automática da Steam.", "Info", "Pronto");
    }

    private bool CanStartIdle() => TryParseAppId(out _);

    private bool CanSaveManualPath() => !string.IsNullOrWhiteSpace(ManualTransformicePath);

    private bool TryParseAppId(out int parsedAppId) =>
        int.TryParse(AppId.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out parsedAppId)
        && parsedAppId > 0;

    private void QueueGameNameLookup()
    {
        _gameNameLookupCts?.Cancel();
        _gameNameLookupCts?.Dispose();
        _gameNameLookupCts = null;

        if (!TryParseAppId(out var targetAppId))
        {
            HasDetectedGameInfo = false;
            DetectedGameName = string.Empty;
            _lastResolvedAppId = null;
            _lastResolvedGameName = null;
            return;
        }

        var cts = new CancellationTokenSource();
        _gameNameLookupCts = cts;
        _ = LookupGameNameDebouncedAsync(targetAppId, cts.Token);
    }

    private async Task LookupGameNameDebouncedAsync(int appId, CancellationToken cancellationToken)
    {
        try
        {
            HasDetectedGameInfo = true;
            DetectedGameTone = "Info";
            DetectedGameName = "Buscando nome na Steam...";

            await Task.Delay(450, cancellationToken);

            var gameName = await _resolveGameNameUseCase.ExecuteAsync(appId, cancellationToken);

            if (cancellationToken.IsCancellationRequested)
            {
                return;
            }

            if (!string.IsNullOrWhiteSpace(gameName))
            {
                _lastResolvedAppId = appId;
                _lastResolvedGameName = gameName;
                DetectedGameTone = "Success";
                DetectedGameName = gameName;
            }
            else
            {
                _lastResolvedAppId = null;
                _lastResolvedGameName = null;
                DetectedGameTone = "Warning";
                DetectedGameName = "Jogo não encontrado na Steam Store";
            }
        }
        catch (OperationCanceledException)
        {
            // Digitação em andamento: consulta anterior cancelada.
        }
    }

    private async Task UpdateCurrentAppIdGameNameAsync(int appId)
    {
        var savedLabel = SavedAppIds.FirstOrDefault(item => item.AppId == appId)?.Label;

        if (!string.IsNullOrWhiteSpace(savedLabel))
        {
            CurrentAppIdSubtitle = savedLabel;
            return;
        }

        CurrentAppIdSubtitle = DefaultAppIdSubtitle;

        var resolvedName = await _resolveGameNameUseCase.ExecuteAsync(appId);

        if (_currentAppIdValue == appId && !string.IsNullOrWhiteSpace(resolvedName))
        {
            CurrentAppIdSubtitle = resolvedName;
        }
    }

    private async Task ResolveAndPersistItemLabelAsync(SavedAppIdItemViewModel item)
    {
        var resolvedName = await _resolveGameNameUseCase.ExecuteAsync(item.AppId);

        if (string.IsNullOrWhiteSpace(resolvedName))
        {
            return;
        }

        item.SetLabel(resolvedName);
        _manageSavedAppIdsUseCase.UpdateLabel(item.AppId, resolvedName);

        if (_currentAppIdValue == item.AppId)
        {
            CurrentAppIdSubtitle = resolvedName;
        }
    }

    private void LoadSavedAppIds()
    {
        SavedAppIds.Clear();

        foreach (var entry in _manageSavedAppIdsUseCase.GetAll())
        {
            var item = new SavedAppIdItemViewModel(
                entry.AppId,
                entry.Label,
                isActive: _currentAppIdValue == entry.AppId);

            SavedAppIds.Add(item);

            if (string.IsNullOrWhiteSpace(item.Label))
            {
                _ = ResolveAndPersistItemLabelAsync(item);
            }
        }
    }

    private void SyncActiveSavedAppId()
    {
        foreach (var item in SavedAppIds)
        {
            item.IsActive = _currentAppIdValue == item.AppId;
        }
    }

    private void RefreshTransformiceState(bool prefillAppId)
    {
        var resolved = _resolveTransformicePathUseCase.Execute();

        if (resolved.Path is null)
        {
            TransformicePathText = "Não encontrada — informe o caminho manualmente abaixo.";
            TransformiceResolvedPath = "Não encontrada — informe o caminho manualmente.";
            PathOriginLabel = "Pendente";
            IsTransformicePathFound = false;
            IsManualPathConfigured = false;
            ShowManualPathEditor = true;
            _currentAppIdValue = null;
            CurrentAppIdText = "Não configurado (pasta do Transformice não encontrada)";
            CurrentAppIdDisplay = "—";
            CurrentAppIdSubtitle = DefaultAppIdSubtitle;
            SyncActiveSavedAppId();
            SetStatus("Pasta do Transformice não encontrada. Defina o caminho manualmente para começar.", "Warning", "Pasta pendente");
            return;
        }

        var originLabel = resolved.IsManual ? "manual" : "detectada automaticamente";
        TransformicePathText = $"{resolved.Path} ({originLabel})";
        TransformiceResolvedPath = resolved.Path;
        PathOriginLabel = resolved.IsManual ? "Manual" : "Automática";
        IsTransformicePathFound = true;
        IsManualPathConfigured = resolved.IsManual;
        ShowManualPathEditor = false;

        if (resolved.IsManual)
        {
            ManualTransformicePath = resolved.Path;
        }

        LoadCurrentAppId(prefillAppId);
        SetStatus("Tudo pronto. Informe um AppID e clique em Iniciar Idle.", "Info", "Pronto");
    }

    private void LoadCurrentAppId(bool prefillAppId)
    {
        var currentAppId = _getCurrentAppIdUseCase.Execute();

        if (currentAppId is null)
        {
            _currentAppIdValue = null;
            CurrentAppIdText = "Não configurado (steam_appid.txt não encontrado)";
            CurrentAppIdDisplay = "—";
            CurrentAppIdSubtitle = DefaultAppIdSubtitle;
            SyncActiveSavedAppId();
            return;
        }

        var formatted = currentAppId.Value.ToString(CultureInfo.InvariantCulture);
        _currentAppIdValue = currentAppId.Value;
        CurrentAppIdText = formatted;
        CurrentAppIdDisplay = formatted;
        SyncActiveSavedAppId();
        _ = UpdateCurrentAppIdGameNameAsync(currentAppId.Value);

        if (prefillAppId)
        {
            AppId = formatted;
        }
    }

    private void SetStatus(string message, string tone, string badge)
    {
        StatusMessage = message;
        StatusTone = tone;
        StatusBadgeText = badge;
    }

    private static (string Message, string Tone, string Badge) MapResultToFeedback(StartGameResult result, int targetAppId) =>
        result switch
        {
            StartGameResult.Success =>
                ($"Transformice iniciado com steam_appid.txt definido para {targetAppId}.", "Success", "Ativo"),
            StartGameResult.InvalidAppId =>
                ("AppID inválido. Informe um número inteiro positivo.", "Warning", "Inválido"),
            StartGameResult.GameNotInstalled =>
                ("Transformice não está instalado na Steam.", "Warning", "Não instalado"),
            StartGameResult.InstallationRequested =>
                ("Transformice não foi encontrado automaticamente nem no caminho manual. A instalação foi solicitada na Steam; você também pode informar a pasta manualmente.", "Warning", "Instalando"),
            StartGameResult.InstallationFailed =>
                ("Não foi possível solicitar a instalação do Transformice na Steam. Informe a pasta manualmente.", "Error", "Erro"),
            StartGameResult.GamePathNotFound =>
                ("Pasta de instalação do Transformice não encontrada. Informe o caminho manualmente.", "Warning", "Pasta pendente"),
            StartGameResult.AppIdUpdateFailed =>
                ("Falha ao atualizar o arquivo steam_appid.txt na pasta do Transformice.", "Error", "Erro"),
            StartGameResult.LaunchFailed =>
                ("O steam_appid.txt foi atualizado, mas não foi possível iniciar o Transformice.", "Error", "Erro"),
            _ =>
                ("Ocorreu um erro inesperado. Consulte os logs para mais detalhes.", "Error", "Erro")
        };

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
