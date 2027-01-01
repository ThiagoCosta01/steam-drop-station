# SteamDropStation

Aplicação desktop em C# e WPF para manter jogos selecionados com status de aberto na Steam utilizando o **Transformice** (`AppID 335240`) e o arquivo `steam_appid.txt`, com foco no gerenciamento e automação de drops de *Steam Trading Cards*.

## Como funciona

1. O usuário informa o `AppID` do jogo desejado na aba **Manual**.
2. A aplicação localiza a pasta de instalação do **Transformice** na Steam (consultando o Registro do Windows e `libraryfolders.vdf`, incluindo bibliotecas em outros discos).
   - Caso não seja encontrada automaticamente, você pode **informar ou selecionar manualmente a pasta do Transformice** na interface (o caminho fica salvo em `%LocalAppData%\SteamDropStation\settings.json`).
   - Se nenhum caminho válido estiver disponível, ao clicar em **Iniciar Idle** a aplicação solicita a instalação via `steam://install/335240` e mantém o campo de caminho manual visível.
3. O arquivo `steam_appid.txt` (ou `Steam_appid.txt`, preservando o nome existente) dentro da pasta do Transformice é atualizado com o `AppID` escolhido (gravado em UTF-8 sem BOM).
4. Caso o **Transformice** já esteja em execução, o processo é encerrado automaticamente e iniciado novamente com `WorkingDirectory` apontando para a sua pasta de instalação, fazendo a Steam reconhecer o novo `AppID`.

## Modos de operação

- **Manual:** informa o `AppID`, atualiza o `steam_appid.txt` do Transformice e inicia o processo. Exibe o `AppID` configurado atualmente e o status da operação.
- **Automático (planejado):** consultará os jogos disponíveis, identificará os que possuem drops restantes e gerenciará a fila automaticamente.

## Funcionalidades

- [x] Drop manual por `AppID` via `steam_appid.txt` do Transformice
- [x] Reinício automático do processo do Transformice caso já esteja aberto
- [x] Busca automática do nome do jogo pelo `AppID` via API pública gratuita da Steam Store (`appdetails`, sem necessidade de API key) com cache em memória
- [x] Lista de `AppID`s salvos no modo manual (adicionar com apelido opcional ou nome detectado automaticamente, play/troca rápida, destaque do ativo e remoção)
- [x] Leitura do `AppID` atualmente configurado no `steam_appid.txt`
- [x] Descoberta de bibliotecas Steam via `libraryfolders.vdf`
- [x] Configuração manual da pasta do Transformice (com seletor de pasta e persistência em `%LocalAppData%\SteamDropStation\settings.json`)
- [x] Solicitação automática de instalação do Transformice quando ausente
- [x] Logging estruturado em arquivo diário e console (Serilog)
- [x] Testes unitários cobrindo `Domain`, `Application` e `Infrastructure`
- [ ] Consulta de jogos do usuário (Steam Web API)
- [ ] Identificação de drops disponíveis
- [ ] Drop automático
- [ ] Fila de jogos
- [ ] Monitoramento e encerramento do processo pela interface
- [ ] Histórico de drops
- [ ] Configurações da aplicação

## Tecnologias

- **C#** / **.NET 10** (`net10.0` e `net10.0-windows`)
- **WPF** / **XAML**
- **MVVM**
- **Microsoft.Extensions.DependencyInjection** & **Logging**
- **Serilog** (Console + File)
- **xUnit**

## Arquitetura

O projeto utiliza **Clean Architecture**, com **MVVM** na camada de apresentação:

```text
┌─────────────────────────────────────┐
│       SteamDropStation.WPF          │
│              MVVM                   │
└──────────────────┬──────────────────┘
                   │
                   ▼
┌─────────────────────────────────────┐
│     SteamDropStation.Application    │
│       Use Cases / Interfaces        │
└──────────────────┬──────────────────┘
                   │
                   ▼
┌─────────────────────────────────────┐
│       SteamDropStation.Domain       │
│    Entities / Constants / Enums     │
└─────────────────────────────────────┘
                   ▲
                   │
┌──────────────────┴──────────────────┐
│   SteamDropStation.Infrastructure   │
│   Steam / Registry / steam_appid    │
└─────────────────────────────────────┘
```

## Camadas

| Projeto | Framework | Responsabilidade |
| --- | --- | --- |
| `SteamDropStation.Domain` | `net10.0` | Entidades (`Game`, `TransformiceGame`), constantes (`SteamConstants`) e enums (`DropMode`, `DropStatus`, `StartGameResult`). |
| `SteamDropStation.Application` | `net10.0` | Interfaces (`IGameInstallationService`, `ISteamAppIdFileService`, `ITransformicePathStore`, `ISavedAppIdStore`, `ISteamGameInfoService`), modelos (`TransformicePathResult`, `SavePathResult`, `SavedAppIdEntry`, `SaveAppIdResult`) e casos de uso (`StartManualIdleUseCase`, `GetCurrentAppIdUseCase`, `ResolveTransformicePathUseCase`, `SaveManualTransformicePathUseCase`, `ManageSavedAppIdsUseCase`, `ResolveGameNameUseCase`). |
| `SteamDropStation.Infrastructure` | `net10.0-windows` | Implementações de acesso à Steam (`SteamService`), consulta pública de nomes (`SteamStoreGameInfoService`), manipulação do `steam_appid.txt` (`SteamAppIdFileService`) e persistência em `settings.json` (`JsonSettingsFile`, `JsonTransformicePathStore`, `JsonSavedAppIdStore`). |
| `SteamDropStation.WPF` | `net10.0-windows` | Interface gráfica WPF, ViewModels, Commands, DI e configuração de logs. |
| `SteamDropStation.Tests` | `net10.0-windows` | Testes unitários e de integração com xUnit. |

## Fluxo de execução (modo manual)

```text
ManualView
  ↓
ManualViewModel (validação + binding)
  ├── SaveManualTransformicePathUseCase → ITransformicePathStore → JsonTransformicePathStore (settings.json)
  └── StartManualIdleUseCase
        ├── ResolveTransformicePathUseCase → detecção Steam ou caminho manual salvo
        ├── IGameInstallationService       → SteamService (localiza/instala/inicia Transformice)
        └── ISteamAppIdFileService         → SteamAppIdFileService (lê/grava steam_appid.txt)
```

## Pré-requisitos

- Windows 10/11
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- Cliente Steam instalado (com o jogo **Transformice** instalado para execução manual)

## Como compilar, testar e executar

```powershell
# Compilar toda a solução
dotnet build SteamDropStation.slnx

# Executar os testes automatizados
dotnet test SteamDropStation.slnx

# Executar a aplicação WPF
dotnet run --project SteamDropStation.WPF
```

Os logs de execução são gravados em `Logs/steamdropstation-YYYYMMDD.log` dentro do diretório de saída do executável (retenção de 30 dias).

## Documentação completa

A documentação detalhada do projeto está organizada na pasta [`docs/`](./docs/README.md):

- [Arquitetura](./docs/arquitetura.md)
- [Fluxo de Execução](./docs/fluxo-execucao.md)
- [Guia de Uso](./docs/guia-de-uso.md)
- [Configuração e Logs](./docs/configuracao-e-logs.md)
- [Desenvolvimento e Testes](./docs/desenvolvimento-e-testes.md)
- [Design System (Interface)](./docs/interface/design-system.md)
