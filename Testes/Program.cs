using App.Models;
using MongoDB.Bson;

var falhas = 0;
var total = 0;

void Igual<T>(string caso, T esperado, T obtido)
{
    total++;
    var passou = EqualityComparer<T>.Default.Equals(esperado, obtido);
    if (!passou)
    {
        falhas++;
    }

    Console.WriteLine($"{(passou ? "ok   " : "FALHA")} {caso}" + (passou ? "" : $" (esperado {esperado}, veio {obtido})"));
}

var hoje = new DateTime(2026, 12, 19);

// Um produto com as semanas passadas informadas como (assou, sobrou).
ProdutoFornada Produto(params (int Assou, int Sobrou)[] semanas) => new(
    "p", "Teste", TipoPao.Frances,
    semanas.Select((s, i) => new Semana(hoje.AddDays(-7 * (semanas.Length - i)), s.Assou, s.Sobrou)).ToList(),
    null);

// Média de quatro semanas: vendeu 18, 20, 22 e 23, média 20,75.
Igual("média de quatro semanas arredonda para cima", 21, Produto((20, 2), (22, 2), (24, 2), (26, 3)).AssarHoje);

// Dia sem sobra: vendeu 18, 22, 22 e 24, média 21,5, mais 10% = 23,65.
Igual("dia sem sobra soma 10%", 24, Produto((20, 2), (22, 0), (24, 2), (26, 2)).AssarHoje);
Igual("os 10% entram uma vez só", 110, Produto((100, 0), (100, 0), (100, 0), (100, 0)).AssarHoje);

// Produto sem histórico.
Igual("sem histórico não há sugestão", null, Produto().AssarHoje);

var dados = new DadosDeExemplo();
var agora = Brasilia.Hoje;
ProdutoFornada Ler(string id) => dados.Listar(agora).Single(p => p.Id == id);

dados.Incluir("ex7", TipoPao.Frances, agora);
dados.Salvar("ex7", new Semana(agora, 30, 0));
Igual("produto novo: a anotação de hoje não vira sugestão de hoje", null, Ler("ex7").AssarHoje);

// Sobra maior que o assado.
Igual("sobra maior que o assado dá aviso", true, Anotacao.Conferir(10, 20)?.StartsWith("Não pode sobrar") ?? false);
Igual("sobra igual ao assado é aceita", null, Anotacao.Conferir(10, 10));

// Salvar duas vezes no mesmo dia.
var antes = Ler("ex1");
dados.Salvar("ex1", new Semana(agora, 200, 5));
dados.Salvar("ex1", new Semana(agora, 210, 8));
var depois = Ler("ex1");

Igual("salvar de novo corrige o assado, não soma", 210, depois.Hoje?.Assou);
Igual("salvar de novo corrige a sobra, não soma", 8, depois.Hoje?.Sobrou);
Igual("salvar hoje não muda a sugestão de hoje", antes.AssarHoje, depois.AssarHoje);

// No banco, o mesmo produto e dia caem sempre no mesmo _id.
var idHoje = DtoFornadaDiaria.IdDoDia("ex1", "2026-12-19");
Igual("mesmo produto e dia, mesmo _id", idHoje, DtoFornadaDiaria.IdDoDia("ex1", "2026-12-19"));
Igual("outro dia, outro _id", false, idHoje == DtoFornadaDiaria.IdDoDia("ex1", "2026-12-20"));
Igual("o _id é um ObjectId válido", true, ObjectId.TryParse(idHoje, out _));

Console.WriteLine();
Console.WriteLine($"{total - falhas} de {total} passaram.");
return falhas == 0 ? 0 : 1;
