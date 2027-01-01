# Documentação — SteamDropStation

Bem-vindo à documentação técnica e de uso do **SteamDropStation**, aplicação desktop em C# / .NET 10 / WPF para manter jogos selecionados com status ativo na Steam utilizando o **Transformice** (`AppID 335240`) e o arquivo `steam_appid.txt`.

## Índice

| Documento | Descrição |
| --- | --- |
| [Arquitetura](./arquitetura.md) | Organização em Clean Architecture + MVVM, responsabilidades das camadas, injeção de dependência e decisões de design. |
| [Fluxo de Execução](./fluxo-execucao.md) | Passo a passo do idle manual, resolução do caminho do Transformice, reinício seguro do processo e consulta de nomes via Steam Store API. |
| [Guia de Uso](./guia-de-uso.md) | Pré-requisitos, primeira execução, modo manual, caminho manual da pasta e lista de troca rápida. |
| [Configuração e Logs](./configuracao-e-logs.md) | Schema do `settings.json`, leitura do Registro do Windows, `libraryfolders.vdf`, Serilog e solução de problemas. |
| [Desenvolvimento e Testes](./desenvolvimento-e-testes.md) | Estrutura de testes xUnit, comandos de build/test, boas práticas e roadmap do projeto. |
| [Design System (Interface)](./interface/design-system.md) | Paleta dark navy/slate, tipografia, ícones vetoriais, componentes XAML e referências visuais. |

## Visão rápida

- **Plataforma:** Windows 10/11
- **Runtime / SDK:** .NET 10 (`net10.0` / `net10.0-windows`)
- **UI:** WPF com `WindowChrome` customizado e tema dark moderno
- **Testes:** xUnit (unitários e integração)
- **Logs:** Serilog (Console + arquivo diário)
- **API externa:** `https://store.steampowered.com/api/appdetails` (pública, gratuita e sem API key)

> Consulte o [README principal](../README.md) para uma apresentação resumida e comandos rápidos de execução.
