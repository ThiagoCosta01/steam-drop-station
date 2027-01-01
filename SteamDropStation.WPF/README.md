# Estrutura do projeto `SteamDropStation.WPF`

- `App.xaml` / `App.xaml.cs` → configuração global, dicionários de recursos do tema, injeção de dependência (`ServiceCollection`) e inicialização do Serilog.
- `Resources/Theme.xaml` → paleta dark navy/slate, gradientes, brilho atmosférico, tipografia e estilos de card (`SurfaceCard`).
- `Resources/Icons.xaml` → ícones vetoriais (`Geometry`) usados na sidebar, botões, KPIs e indicadores de status.
- `Resources/Controls.xaml` → estilos modernos para botões (primário em gradiente, secundário, ghost e controles de janela), `TextBox`, `RadioButton` da barra lateral e `ScrollBar`.
- `Logging/LoggingConfiguration.cs` → configuração dos sinks de log (Console e arquivo diário em `Logs/`).
- `MainWindow.xaml` / `MainWindow.xaml.cs` → janela principal com `WindowChrome` customizado, barra lateral de navegação (**Manual** / **Automático**) e card de status do host Transformice.
- `Views/ManualView.xaml` / `ManualView.xaml.cs` → dashboard do modo manual (hero banner, KPIs de `AppID`/host/origem da pasta, controle de execução, lista de `AppID`s salvos para troca rápida e seletor manual de pasta via `OpenFolderDialog`).
- `Views/AutomaticView.xaml` / `AutomaticView.xaml.cs` → visualização dos módulos planejados para o modo automático.
- `ViewModels/ManualViewModel.cs` → estado, validação, busca automática do nome do jogo por `AppID` (com debounce), feedback visual (`StatusTone`, `StatusBadgeText`), gerenciamento da lista de `AppID`s salvos e comandos da tela manual (`INotifyPropertyChanged`).
- `ViewModels/SavedAppIdItemViewModel.cs` → item observável da lista de `AppID`s salvos com estado `IsActive` e atualização dinâmica de `Label`.
- `Commands/RelayCommand.cs` → implementações `RelayCommand` e `RelayCommand<T>` com suporte a `CanExecute`.

A lógica de negócio e integrações externas permanecem fora da interface, nas camadas `Domain`, `Application` e `Infrastructure`.
