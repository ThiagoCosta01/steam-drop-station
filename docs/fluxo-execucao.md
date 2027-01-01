# Fluxo de Execução

Este documento descreve os principais fluxos em tempo de execução do **SteamDropStation**.

## 1. Resolução do caminho do Transformice

Sempre que o app carrega ou tenta iniciar o idle, `ResolveTransformicePathUseCase` executa a seguinte ordem:

```mermaid
flowchart TD
    A["ResolveTransformicePathUseCase.Execute()"] --> B["SteamService.GetInstallPath(335240)"]
    B --> C{"Encontrado via Steam?"}
    C -- Sim --> D["Retorna caminho (IsManual = false)"]
    C -- Não --> E["ITransformicePathStore.GetManualPath()"]
    E --> F{"Caminho salvo existe no disco?"}
    F -- Sim --> G["Retorna caminho (IsManual = true)"]
    F -- Não --> H["Retorna Path = null"]
```

A descoberta automática em `SteamService`:
1. Lê `SteamPath` em `HKCU\Software\Valve\Steam` (com fallback para `HKLM\SOFTWARE\WOW6432Node\Valve\Steam` e `HKLM\SOFTWARE\Valve\Steam`).
2. Lê `steamapps\libraryfolders.vdf` para incluir bibliotecas Steam em outros discos.
3. Procura `steamapps\appmanifest_335240.acf` em cada biblioteca.
4. Extrai `"installdir"` via regex e confirma que `steamapps\common\{installdir}` existe.

## 2. Início e troca de jogo no modo manual

```mermaid
sequenceDiagram
    actor User as Usuário
    participant VM as ManualViewModel
    participant UC as StartManualIdleUseCase
    participant Res as ResolveTransformicePathUseCase
    participant File as SteamAppIdFileService
    participant Steam as SteamService

    User->>VM: Clica em "Iniciar Idle" ou "Trocar / Play"
    VM->>UC: Execute(targetAppId)
    UC->>Res: Execute()
    alt Pasta não encontrada
        UC->>Steam: InstallGame(335240)
        Steam-->>UC: true / false
        UC-->>VM: InstallationRequested / InstallationFailed
        VM-->>User: Exibe painel de caminho manual + status
    else Pasta encontrada
        UC->>File: WriteAppId(transformicePath, targetAppId)
        UC->>Steam: Launch(transformicePath)
        Steam->>Steam: CloseRunningProcesses("Transformice")
        Steam->>Steam: Process.Start(Transformice.exe, WorkingDirectory = transformicePath)
        UC-->>VM: Success
        VM-->>User: Atualiza KPI, destaque ATIVO e status
    end
```

### Comportamento de reinício em `SteamService.Launch`

Antes de iniciar o jogo novamente, `SteamService.Launch(string gamePath)`:
1. Seleciona o executável principal em `gamePath` (priorizando o `.exe` com o mesmo nome da pasta e ignorando auxiliares como `unins*`, `crash*`, `vc_redist*`).
2. Obtém o nome do processo (`Path.GetFileNameWithoutExtension(executable)`).
3. Consulta `Process.GetProcessesByName(processName)` e ignora o próprio `Environment.ProcessId`.
4. Para cada instância encontrada:
   - Tenta fechamento gracioso via `CloseMainWindow()` e aguarda até `3s` (`WaitForExit(3000)`).
   - Se permanecer aberta, encerra com `Kill(entireProcessTree: true)` e aguarda até `5s` (`WaitForExit(5000)`).
   - Ignora `InvalidOperationException` caso o processo já tenha saído entre a enumeração e o encerramento.
5. Inicia o novo processo com `WorkingDirectory = gamePath` e `UseShellExecute = true`.

> **Observação:** após o reinício do executável, o cliente Steam pode levar alguns segundos para atualizar o status exibido para o novo `AppID`.

## 3. Consulta automática do nome do jogo

Quando o usuário digita um `AppID` válido na aba **Manual**:
1. `ManualViewModel` cancela qualquer consulta anterior pendente (`CancellationTokenSource`).
2. Aguarda **450 ms** (*debounce*) para evitar chamadas intermediárias enquanto o usuário digita.
3. Executa `ResolveGameNameUseCase.ExecuteAsync(appId)`.
4. `SteamStoreGameInfoService` verifica primeiro o cache em memória; se ausente, faz `GET` em:
   ```text
   https://store.steampowered.com/api/appdetails?appids={appId}&filters=basic
   ```
5. Atualiza o banner **Jogo na Steam** com o nome encontrado (ou aviso caso não exista/esteja offline).
6. Ao clicar em **Adicionar à lista**, se o campo **Nome / Apelido** estiver em branco, o nome detectado é gravado automaticamente em `settings.json`.
7. Na inicialização do app, itens salvos antigos que não possuam apelido têm seus nomes buscados e persistidos em segundo plano.

## 4. Códigos de retorno (`StartGameResult`)

| Valor | Significado | Ação na interface |
| --- | --- | --- |
| `Success` | `steam_appid.txt` atualizado e Transformice iniciado. | Badge `Ativo` (verde), atualiza KPI e item ativo. |
| `InvalidAppId` | `AppID` menor ou igual a zero. | Badge `Inválido` (âmbar). |
| `GameNotInstalled` | Jogo não instalado. | Badge `Não instalado` (âmbar). |
| `InstallationRequested` | Instalação via `steam://install/335240` disparada. | Badge `Instalando` e abre editor de caminho manual. |
| `InstallationFailed` | Falha ao abrir o protocolo da Steam. | Badge `Erro` (vermelho). |
| `GamePathNotFound` | Pasta do Transformice ausente. | Badge `Pasta pendente` e abre editor de caminho manual. |
| `AppIdUpdateFailed` | Erro ao gravar `steam_appid.txt`. | Badge `Erro` (vermelho), não inicia o jogo. |
| `LaunchFailed` | Erro ao encerrar/iniciar o executável. | Badge `Erro` (vermelho). |
| `GenericError` | Exceção inesperada registrada no log. | Badge `Erro` (vermelho). |
