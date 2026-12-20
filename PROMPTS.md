# Pedidos feitos ao Claude

Cada pedido digitado no VS Code para criar este projeto, na ordem, com a data e a hora do envio e o texto inteiro.

## Pedido 1, 19/12/2026 às 18:19:58

Leia a pasta fornada-de-hoje. Ela tem o modelo de telas do Venda ERP. Vamos fazer um app bem simples para padaria: uma tela só, que diz quanto assar hoje de cada produto, olhando o que vendeu e o que sobrou nos mesmos dias da semana. Me explique em poucas linhas como você faria. Ainda não programe.

## Pedido 2, 19/12/2026 às 18:21:27

Crie um CLAUDE.md com as regras. A tela é Razor, com HTML, CSS e SVG puros, e o mínimo de JavaScript. Nada de Angular, de outro framework ou de biblioteca nova. Trabalhe só nesta pasta. Não altere a pasta VendaERP.Core, nem as linhas DBSettings e DBAccess do Program.cs. Não abra o appsettings.json. O app já roda com dotnet watch na porta 5210, então não inicie outro. Não abra navegador, a página já fica aberta aqui ao lado. Mude os arquivos pela edição normal, sem script no terminal. Não instale pacotes nem baixe programas. Com DADOS_DE_EXEMPLO=1, em desenvolvimento, os dados ficam só na memória. Só nesse modo, a página também precisa abrir e salvar dentro da prévia do VS Code, que não manda cookie.

## Pedido 3, 19/12/2026 às 18:22:14

Agora a página. Deixe só uma, abrindo direto no início, com o título Fornada de Hoje. Troque a barra cinza do modelo por um topo próprio, com o dia da semana bem grande, e tire os exemplos do menu. O HTML fica na View, e o CSS em um arquivo próprio.

## Pedido 4, 19/12/2026 às 18:25:26

Desenhe a tela. Cada produto é uma assadeira em SVG, vista de cima, com os pães desenhados: francês, sonho, croissant, bolo. Embaixo, o nome e um número bem grande, que é quanto assar hoje. Depois, uma linha de quatro barrinhas, uma para cada semana passada: a parte cheia é o que vendeu, e a parte só no contorno é o que sobrou. Cores: fundo branco, marrom bem escuro no texto, amarelo trigo nos pães. Sem degradê. Use a fonte Inter, que já está em App/wwwroot/fontes. Crie seis produtos de exemplo, com quatro semanas cada.

## Pedido 5, 19/12/2026 às 18:27:26

Agora a conta, no servidor, em C#. Vendido é o que assou menos o que sobrou. Quanto assar hoje é a média do vendido nos últimos quatro dias iguais a hoje. Se em algum deles não sobrou nada, some 10%, porque pode ter faltado. Arredonde para cima. Em cada produto, dois campos: Assei e Sobrou, com um botão Salvar, e a barra de hoje aparece na hora. Não deixe sobrar mais do que assou: mostre o aviso no próprio produto. Um botão no topo inclui produto.

## Pedido 6, 19/12/2026 às 18:31:44

Grave no banco do ERP, em uma coleção própria, usando o DBAccess, com um registro por produto e por dia. O produto vem do cadastro do ERP, só para leitura. Salvar de novo no mesmo dia corrige o número, não soma. Use o horário de Brasília.

## Pedido 7, 19/12/2026 às 18:36:32

Por último, crie um projeto Testes, pequeno e sem banco de dados: média de quatro semanas, dia em que não sobrou nada, produto sem histórico, sobra maior que o assado e salvar duas vezes no mesmo dia. A referência ao MongoDB.Bson tem que seguir a configuração do build, Debug ou Release. Compile tudo e me diga o resultado.
