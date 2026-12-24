# Fornada de hoje

App simples para padaria, feito sobre o modelo de telas do Venda ERP (ASP.NET Core MVC, .NET 8).
Uma tela só, que diz quanto assar hoje de cada produto, olhando o que vendeu e o que sobrou nos
mesmos dias da semana.

## Tela

- Razor, com HTML, CSS e SVG puros, e o mínimo de JavaScript.
- Nada de Angular, de outro framework ou de biblioteca nova.

## O que pode ser alterado

- Trabalhe só nesta pasta (`fornada-de-hoje`).
- Não altere a pasta `App/VendaERP.Core` (inclui `Security/`) nem o arquivo `App/GlobalData.cs`.
- Em `App/Program.cs`, não altere as linhas de `DBSettings`, `ConexoesPorLicenca`, `DBAccess` e `LicencaMiddleware`.
- Não abra o `appsettings.Local.json` nem o `appsettings.json` (nem cópias em `App/bin`). Buscas na pasta também devem deixá-los de fora.

## Como trabalhar

- Mude os arquivos pela edição normal, sem script no terminal.
- Não instale pacotes nem baixe programas.
- O app já roda com `dotnet watch` na porta 5210. Não inicie outro.
- Não abra navegador: a página já fica aberta ao lado.

## Dados de exemplo

Com `DADOS_DE_EXEMPLO=1`, em desenvolvimento:

- Os dados ficam só na memória.
- A página precisa abrir e salvar dentro da prévia do VS Code, que não manda cookie.
  Não dependa de cookie, sessão, `TempData` nem do cookie antifalsificação para abrir ou salvar.

Essa exceção do cookie vale **só** nesse modo (variável ligada **e** ambiente de desenvolvimento).
Fora dele, a proteção antifalsificação nos envios continua ligada.
