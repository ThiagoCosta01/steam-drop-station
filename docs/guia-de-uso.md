# Guia de Uso

## Pré-requisitos

- **Windows 10 ou 11**
- **[.NET 10 SDK](https://dotnet.microsoft.com/download)** (para compilar/executar a partir do código-fonte)
- **Cliente Steam** instalado e autenticado
- **Transformice** (`AppID 335240`) instalado na Steam
- Conexão com a internet (opcional — usada apenas para buscar automaticamente os nomes dos jogos)

## Executando a aplicação

Pelo terminal, na raiz do repositório:

```powershell
dotnet run --project SteamDropStation.WPF
```

Ou abra `SteamDropStation.slnx` no Visual Studio e pressione `F5` com `SteamDropStation.WPF` como projeto de inicialização.

## Usando o modo Manual

### 1. Verifique a pasta do Transformice
Ao abrir o app, o card **Pasta do Transformice** mostra o diretório detectado automaticamente (ou `Não encontrada` se estiver em local não reconhecido).

Se precisar configurar manualmente:
1. Clique em **Definir / Alterar pasta**.
2. Clique em **Procurar** para abrir o seletor de pastas do Windows (ou cole o caminho diretamente no campo).
3. Clique em **Salvar pasta** — o caminho é persistido automaticamente.
4. Para voltar à detecção automática, clique em **Limpar**.

### 2. Iniciar idle para um jogo
1. No campo **Steam AppID**, digite o número do jogo desejado na Steam (ex.: `440` para *Team Fortress 2*, `730` para *Counter-Strike 2*, `570` para *Dota 2*).
   - O app exibe o nome oficial encontrado na Steam logo abaixo dos campos.
2. Clique em **Iniciar Idle**.
   - Se o **Transformice** já estiver aberto, ele será fechado e iniciado novamente com o novo `steam_appid.txt`.
3. Acompanhe o card **Status** e o KPI **AppID Atual** no topo da tela.

### 3. Lista de AppIDs salvos (troca rápida)
1. Informe o **Steam AppID**.
2. Opcionalmente, preencha **Nome / Apelido**. Se deixar em branco, o app salva o nome obtido automaticamente da Steam.
3. Clique em **Adicionar à lista**.
4. No card **AppIDs Salvos**:
   - O item correspondente ao `steam_appid.txt` atual aparece destacado com borda ciano, ponto verde e selo **`ATIVO`**.
   - Clique em **Trocar / Play** para encerrar a instância atual do Transformice, atualizar o `steam_appid.txt` e iniciar o jogo selecionado com um único clique.
   - Clique no ícone de lixeira (**Remover**) para excluir o item da lista.

## Onde encontrar o AppID de um jogo na Steam

O `AppID` é o número presente na URL da loja Steam:

```text
https://store.steampowered.com/app/440/Team_Fortress_2/
                                   ^^^
                                  AppID
```
