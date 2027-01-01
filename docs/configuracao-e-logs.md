# Configuração e Logs

## Arquivo de configurações (`settings.json`)

As preferências do usuário são armazenadas em:

```text
%LocalAppData%\SteamDropStation\settings.json
```

Exemplo de conteúdo:

```json
{
  "ManualTransformicePath": "D:\\SteamLibrary\\steamapps\\common\\Transformice",
  "SavedAppIds": [
    {
      "AppId": 440,
      "Label": "Team Fortress 2"
    },
    {
      "AppId": 730,
      "Label": "Counter-Strike 2"
    }
  ]
}
```

| Campo | Tipo | Descrição |
| --- | --- | --- |
| `ManualTransformicePath` | `string?` | Caminho manual da pasta do Transformice usado quando a detecção automática falha. |
| `SavedAppIds` | `SavedAppIdEntry[]` | Lista de `AppID`s salvos para troca rápida no modo manual. |
| `SavedAppIds[].AppId` | `int` | Identificador numérico positivo do jogo na Steam. |
| `SavedAppIds[].Label` | `string?` | Apelido informado pelo usuário ou nome obtido automaticamente via Steam Store API. |

> Se o arquivo estiver ausente ou corrompido, o app registra um aviso nos logs e inicializa com valores padrão sem falhar.

## Descoberta de bibliotecas Steam

- Chaves consultadas no Registro do Windows (em ordem de fallback):
  1. `HKCU\Software\Valve\Steam` → `SteamPath`
  2. `HKLM\SOFTWARE\WOW6432Node\Valve\Steam` → `InstallPath`
  3. `HKLM\SOFTWARE\Valve\Steam` → `InstallPath`
- Bibliotecas secundárias são obtidas a partir de `{SteamPath}\steamapps\libraryfolders.vdf`.
- O diretório de instalação do jogo é extraído de `appmanifest_{appId}.acf` (campo `"installdir"`).

## Logs (Serilog)

Configurados em `SteamDropStation.WPF/Logging/LoggingConfiguration.cs`:

- **Nível mínimo:** `Information`
- **Destinos:** Console e arquivo rotativo diário
- **Local:** `{diretório-do-executável}\Logs\steamdropstation-YYYYMMDD.log`
- **Retenção:** 30 arquivos

## Solução de problemas

| Sintoma | Causa provável | Como resolver |
| --- | --- | --- |
| **Pasta do Transformice não encontrada** | Transformice instalado em pasta não indexada pela Steam ou ausente. | Use **Definir / Alterar pasta** e selecione o diretório contendo `Transformice.exe`. |
| **Falha ao atualizar `steam_appid.txt`** | Permissão insuficiente (ex.: diretório protegido) ou arquivo bloqueado. | Verifique permissões da pasta do Transformice e consulte o log detalhado. |
| **Jogo anterior continua aberto na Steam** | Processo demorou para responder ou foi aberto como administrador. | Verifique no Gerenciador de Tarefas se existe `Transformice.exe` elevado; consulte os logs de `CloseRunningProcesses`. |
| **Nome do jogo não aparece ao digitar `AppID`** | Sem internet, timeout (6s), `AppID` inexistente ou item removido/privado na loja. | Preencha o campo **Nome / Apelido** manualmente ou tente novamente quando online. |
| **Erro ao compilar (`apphost.exe` em uso)** | Uma instância do `SteamDropStation.WPF.exe` ainda está aberta. | Feche a janela do app antes de rodar `dotnet build` ou `dotnet run`. |
