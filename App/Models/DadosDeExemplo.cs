namespace App.Models
{
    /// <summary>
    /// Cadastro e anotações só na memória, usados com DADOS_DE_EXEMPLO=1 em desenvolvimento.
    /// Tudo se perde quando o app reinicia.
    /// </summary>
    public class DadosDeExemplo : IFornadaDados
    {
        private class NaTela
        {
            public string Id { get; init; } = "";
            public TipoPao Tipo { get; init; }
            public Dictionary<DateTime, Semana> Dias { get; } = new();
        }

        private readonly object _trava = new();
        private readonly List<NaTela> _tela = new();

        // Faz as vezes do cadastro do ERP. Os seis primeiros já começam na tela.
        private readonly ProdutoCadastro[] _cadastro = new[]
        {
            "Pão francês", "Sonho", "Croissant", "Bolo", "Pão de queijo", "Broa de milho",
            "Baguete", "Pão integral", "Pão doce", "Bolo de cenoura", "Rosca"
        }.Select((nome, i) => new ProdutoCadastro($"ex{i + 1}", nome)).ToArray();

        public DadosDeExemplo()
        {
            var hoje = Brasilia.Hoje;

            // (assou, sobrou) de quatro semanas, da mais antiga para a mais recente.
            // A broa é a única sem nenhum dia zerado, para aparecer a conta sem os 10%.
            Semear(hoje, "ex1", TipoPao.Frances, (196, 14), (196, 0), (197, 22), (190, 0));
            Semear(hoje, "ex2", TipoPao.Sonho, (40, 6), (41, 0), (39, 3), (40, 2));
            Semear(hoje, "ex3", TipoPao.Croissant, (27, 5), (25, 0), (27, 8), (25, 1));
            Semear(hoje, "ex4", TipoPao.Bolo, (11, 2), (12, 0), (11, 1), (11, 0));
            Semear(hoje, "ex5", TipoPao.PaoDeQueijo, (108, 12), (110, 0), (108, 20), (108, 4));
            Semear(hoje, "ex6", TipoPao.Broa, (31, 4), (31, 7), (32, 2), (31, 3));
        }

        public IReadOnlyList<ProdutoFornada> Listar(DateTime hoje)
        {
            lock (_trava)
            {
                return _tela.Select(p => new ProdutoFornada(
                    p.Id,
                    _cadastro.First(c => c.Id == p.Id).Nome,
                    p.Tipo,
                    new[] { 28, 21, 14, 7 }
                        .Select(dias => p.Dias.GetValueOrDefault(hoje.AddDays(-dias)))
                        .OfType<Semana>()
                        .ToList(),
                    p.Dias.GetValueOrDefault(hoje))).ToList();
            }
        }

        public IReadOnlyList<ProdutoCadastro> Buscar(string texto, int limite) => _cadastro
            .Where(c => c.Nome.Contains(texto, StringComparison.CurrentCultureIgnoreCase))
            .OrderBy(c => c.Nome, StringComparer.CurrentCultureIgnoreCase)
            .Take(limite)
            .ToList();

        public bool Salvar(string produtoId, Semana anotacao)
        {
            lock (_trava)
            {
                var produto = _tela.FirstOrDefault(p => p.Id == produtoId);
                if (produto == null)
                {
                    return false;
                }

                produto.Dias[anotacao.Dia] = anotacao;
                return true;
            }
        }

        public Inclusao Incluir(string produtoId, TipoPao tipo, DateTime hoje)
        {
            lock (_trava)
            {
                if (_cadastro.All(c => c.Id != produtoId))
                {
                    return Inclusao.NaoEncontrado;
                }

                if (_tela.Any(p => p.Id == produtoId))
                {
                    return Inclusao.JaNaTela;
                }

                if (_tela.Count >= LimitesDaFornada.MaximoNaTela)
                {
                    return Inclusao.TelaCheia;
                }

                _tela.Add(new NaTela { Id = produtoId, Tipo = tipo });
                return Inclusao.Incluido;
            }
        }

        private void Semear(DateTime hoje, string id, TipoPao tipo, params (int Assou, int Sobrou)[] semanas)
        {
            Incluir(id, tipo, hoje);

            for (var i = 0; i < semanas.Length; i++)
            {
                var dia = hoje.AddDays(-7 * (semanas.Length - i));
                Salvar(id, new Semana(dia, semanas[i].Assou, semanas[i].Sobrou));
            }
        }
    }
}
