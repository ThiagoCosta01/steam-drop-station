# Desenvolvimento e Testes

## Comandos essenciais

```powershell
# Restaurar pacotes
dotnet restore SteamDropStation.slnx

# Compilar toda a solução
dotnet build SteamDropStation.slnx

# Executar testes automatizados
dotnet test SteamDropStation.slnx

# Executar a interface WPF
dotnet run --project SteamDropStation.WPF
```

## Estrutura de testes (`SteamDropStation.Tests`)

Os testes utilizam **xUnit 2.9** e seguem a mesma separação de camadas da solução:

```text
SteamDropStation.Tests/
├── Unit/
│   ├── Domain/
│   │   └── GameTests.cs
│   ├── Application/
│   │   ├── GetCurrentAppIdUseCaseTests.cs
│   │   ├── ManageSavedAppIdsUseCaseTests.cs
│   │   ├── ResolveGameNameUseCaseTests.cs
│   │   ├── ResolveTransformicePathUseCaseTests.cs
│   │   ├── SaveManualTransformicePathUseCaseTests.cs
│   │   └── StartManualIdleUseCaseTests.cs
│   └── Infrastructure/
│       ├── JsonSavedAppIdStoreTests.cs
│       ├── JsonTransformicePathStoreTests.cs
│       ├── SteamAppIdFileServiceTests.cs
│       ├── SteamServiceParsingTests.cs
│       └── SteamStoreGameInfoServiceTests.cs
└── Integration/
    └── Infrastructure/
        └── SteamServiceTests.cs   # Teste interativo (Skip)
```

> O teste de integração `Should_Request_Transformice_Installation` está marcado com `Skip` para não abrir o cliente Steam durante execuções automatizadas.

## Diretrizes de contribuição

- Mantenha a regra de dependência da Clean Architecture (`WPF → Application ← Infrastructure`, `Application → Domain`).
- Use `ILogger<T>` para logs estruturados; evite `Console.WriteLine`.
- Mantenha métodos de parse e regras auxiliares como `internal static` em `Infrastructure` quando útil para testes unitários (`InternalsVisibleTo` já configurado para `SteamDropStation.Tests`).
- Atualize os testes unitários e a documentação correspondente em `docs/` ao adicionar ou alterar comportamentos.
- Garanta `0` erros e `0` avisos no build antes de abrir commits.

## Roadmap

- [x] Modo manual por `AppID` via `steam_appid.txt` do Transformice
- [x] Descoberta de bibliotecas Steam via Registro e `libraryfolders.vdf`
- [x] Caminho manual persistido em `settings.json`
- [x] Reinício automático do processo Transformice ao trocar de jogo
- [x] Lista de `AppID`s salvos com troca rápida e remoção
- [x] Busca automática do nome do jogo pela Steam Store API com cache
- [x] Interface dark moderna (bento cards + sidebar + `WindowChrome`)
- [ ] Botão para encerrar o processo do Transformice diretamente pela interface
- [ ] Monitoramento de tempo em execução e status real do processo
- [ ] Integração com Steam Web API (biblioteca e drops restantes)
- [ ] Modo automático com fila de jogos
- [ ] Histórico de sessões e drops
