# Design System — Interface WPF

A interface do **SteamDropStation** foi projetada com tema **dark azul-marinho / slate**, inspirada nas referências visuais armazenadas em [docs/interface/references/](./references/).

## Paleta de cores (`Resources/Theme.xaml`)

| Token | Cor | Uso |
| --- | --- | --- |
| `BgDeepColor` | `#090F1A` | Fundo profundo da janela |
| `BgBaseColor` | `#0C1422` | Superfície base |
| `BgSidebarColor` | `#0E1726` | Barra lateral de navegação |
| `BgCardColor` | `#131F33` | Superfície de cards bento |
| `BgInputColor` | `#0B1320` | Campos de entrada (`TextBox`) |
| `BorderCardColor` | `#223553` | Borda padrão de cards e inputs |
| `AccentBlueColor` | `#2589FF` | Acento primário e estados de foco |
| `AccentCyanColor` | `#29B6F6` | Destaques, indicador ativo da sidebar e badges |
| `SuccessColor` | `#22C55E` | Estado ativo, sucesso e jogo detectado |
| `WarningColor` | `#F59E0B` | Pasta pendente, validação e avisos |
| `ErrorColor` | `#EF4444` | Erros de escrita/execução e hover destrutivo |
| `TextPrimaryColor` | `#F1F5F9` | Títulos e texto principal |
| `TextSecondaryColor` | `#94A8C7` | Descrições e labels secundários |
| `TextMutedColor` | `#647899` | Textos de apoio e eyebrows |

## Tipografia

- **Família:** `Segoe UI Variable Display, Segoe UI`
- **Eyebrow (`EyebrowText`):** `10.5px`, SemiBold, caixa alta, cor `TextMutedBrush`
- **Hero Title (`HeroTitleText`):** `24px`, SemiBold
- **Card Title (`CardTitleText`):** `15px`, SemiBold
- **KPI Value (`KpiValueText`):** `24px`, Light

## Componentes (`Resources/Controls.xaml`)

- **WindowChrome:** barra de título customizada (`44px`) com botões de minimizar, maximizar/restaurar e fechar (hover vermelho).
- **SidebarNavButton:** `RadioButton` com barra lateral azul brilhante e borda sutil quando selecionado.
- **SurfaceCard:** card elevado com gradiente slate, borda `1px`, `CornerRadius="14"` e sombra suave.
- **PrimaryButton:** CTA com gradiente azul→ciano e efeito de brilho ao passar o mouse.
- **SecondaryButton:** botão de apoio com superfície slate e borda iluminada no hover.
- **GhostDangerButton:** botão discreto para ações de remoção, destacando em vermelho suave no hover.
- **ModernTextBox:** campo escuro arredondado (`10px`) com borda e glow azul no foco.

## Ícones (`Resources/Icons.xaml`)

Todos os ícones são definidos como `Geometry` vetorial nativo em XAML (sem fontes externas ou dependências NuGet), garantindo nitidez em qualquer escala de DPI.

## Referências visuais

As imagens de inspiração usadas no redesign permanecem em `docs/interface/references/`:

- `ref1.jpg` — KPIs tipográficos limpos e cards escuros com acento azul.
- `ref2.jpg` — Hero banner atmosférico e navegação lateral com glow.
- `ref3.png` — Hierarquia de sidebar e contraste de cards.
- `ref4.jpg` — Composição bento dark e indicadores de status.
