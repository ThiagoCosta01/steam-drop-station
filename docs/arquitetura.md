# Arquitetura

O **SteamDropStation** adota **Clean Architecture** com **MVVM** na camada de apresentação. O objetivo é manter regras de negócio e casos de uso completamente desacoplados de WPF, sistema de arquivos, Registro do Windows e chamadas HTTP.

## Visão de camadas

```mermaid
flowchart TD
    WPF["SteamDropStation.WPF (MVVM / UI / DI)"]
    APP["SteamDropStation.Application (Use Cases / Ports / Models)"]
    DOM["SteamDropStation.Domain (Entities / Constants / Enums)"]
    INFRA["SteamDropStation.Infrastructure (Steam / JSON / HTTP)"]
    TESTS["SteamDropStation.Tests (xUnit)"]

    WPF --> APP
    WPF --> INFRA
    INFRA --> APP
    APP --> DOM
    TESTS --> DOM
    TESTS --> APP
    TESTS --> INFRA
```

## Responsabilidade por projeto

### `SteamDropStation.Domain` (`net10.0`)
Núcleo do domínio, sem dependências externas.

- **Constantes:** `SteamConstants` (`TransformiceAppId = 335240`, `TransformiceName`, `TransformiceExecutableName`, `SteamAppIdFileName`).
- **Entidades:**
  - `Game` — modelo base com validação de `AppId > 0` e propriedades encapsuladas (`private set`).
  - `TransformiceGame` — especialização do jogo host com `SetInstallationPath(string path)` validado.
- **Enums:** `DropMode`, `DropStatus`, `StartGameResult`.

### `SteamDropStation.Application` (`net10.0`)
Orquestração de fluxos e contratos (ports) sem acoplamento com detalhes de infraestrutura.

- **Interfaces:**
  - `IGameInstallationService` — verificação, descoberta de instalação, solicitação de instalação e inicialização de executáveis.
  - `ISteamAppIdFileService` — localização, leitura e gravação segura de `steam_appid.txt`.
  - `ITransformicePathStore` — persistência do caminho manual do Transformice.
  - `ISavedAppIdStore` — persistência da lista de `AppID`s salvos.
  - `ISteamGameInfoService` — consulta assíncrona do nome oficial de um jogo por `AppID`.
- **Modelos:** `TransformicePathResult`, `SavePathResult`, `SavedAppIdEntry`, `SaveAppIdResult`.
- **Casos de uso:**
  - `ResolveTransformicePathUseCase` — tenta detecção automática via Steam e faz fallback para o caminho manual salvo.
  - `SaveManualTransformicePathUseCase` — valida, normaliza, salva e limpa o caminho manual.
  - `GetCurrentAppIdUseCase` — lê o `AppID` atual em `steam_appid.txt`.
  - `StartManualIdleUseCase` — coordena validação, resolução de caminho, escrita do `steam_appid.txt` e reinício/execução do Transformice.
  - `ManageSavedAppIdsUseCase` — gerencia inclusão, remoção, prevenção de duplicados e atualização de apelido/nome na lista salva.
  - `ResolveGameNameUseCase` — consulta segura e cancelável do nome do jogo pelo `AppID`.

### `SteamDropStation.Infrastructure` (`net10.0-windows`)
Implementações concretas dos contratos da camada `Application`.

- `SteamService` — lê Registro do Windows e `libraryfolders.vdf`, interpreta manifestos `appmanifest_{appId}.acf`, solicita instalação (`steam://install/{appId}`), encerra instâncias já abertas e inicia o executável com `WorkingDirectory` correto.
- `SteamAppIdFileService` — manipula `steam_appid.txt` em **UTF-8 sem BOM** preservando o casing existente do arquivo (ex.: `Steam_appid.txt`).
- `SteamStoreGameInfoService` — consulta `https://store.steampowered.com/api/appdetails?appids={appId}&filters=basic` com cache em memória (`ConcurrentDictionary<int, string>`).
- `JsonSettingsFile` — acesso centralizado e thread-safe (`lock`) ao arquivo `%LocalAppData%\SteamDropStation\settings.json`.
- `JsonTransformicePathStore` / `JsonSavedAppIdStore` — stores específicos compartilhando o mesmo arquivo de configurações.

### `SteamDropStation.WPF` (`net10.0-windows`)
Camada de apresentação desktop.

- `App.xaml` / `App.xaml.cs` — composição do container de DI (`ServiceCollection`), configuração do `HttpClient` compartilhado e inicialização do Serilog.
- `MainWindow` — shell principal com `WindowChrome`, barra lateral de navegação e status do host Transformice.
- `Views/ManualView` — dashboard do modo manual, lista de troca rápida e seletor de pasta via `OpenFolderDialog`.
- `Views/AutomaticView` — visão dos módulos planejados para o modo automático.
- `ViewModels/ManualViewModel` / `SavedAppIdItemViewModel` — estado reativo (`INotifyPropertyChanged`), debounce de consulta à API e comandos.
- `Commands/RelayCommand.cs` — implementações `RelayCommand` e `RelayCommand<T>`.
- `Resources/` — `Theme.xaml`, `Icons.xaml` e `Controls.xaml`.

## Injeção de dependência (DI)

| Serviço / Abstração | Implementação | Ciclo de vida |
| --- | --- | --- |
| `HttpClient` | Instância compartilhada (timeout 6s, `User-Agent`) | Singleton |
| `IGameInstallationService` | `SteamService` | Singleton |
| `ISteamAppIdFileService` | `SteamAppIdFileService` | Singleton |
| `ITransformicePathStore` | `JsonTransformicePathStore` | Singleton |
| `ISavedAppIdStore` | `JsonSavedAppIdStore` | Singleton |
| `ISteamGameInfoService` | `SteamStoreGameInfoService` | Singleton |
| Casos de uso | `*UseCase` | Transient |
| `ManualViewModel` | `ManualViewModel` | Transient |

## Decisões importantes de design

1. **`WorkingDirectory = gamePath` no `Process.Start`:** garante que a Steamworks API encontre o `steam_appid.txt` dentro da pasta do Transformice, e não na pasta do executável do `SteamDropStation`.
2. **UTF-8 sem BOM:** evita falhas de leitura do parser nativo da Steam ao interpretar o número no `steam_appid.txt`.
3. **Reinício seguro do processo em `SteamService.Launch`:** se uma instância do Transformice já estiver aberta, ela é encerrada antes de uma nova ser iniciada para que a Steam reconheça a troca do `steam_appid.txt`.
4. **Arquivo único `settings.json` com `JsonSettingsFile`:** mantém todas as configurações do usuário em um único local, evitando sobrescritas entre stores.
5. **Cache em memória na Steam Store API:** evita requisições repetidas durante a mesma sessão; falhas HTTP ou de rede nunca são cacheadas.
