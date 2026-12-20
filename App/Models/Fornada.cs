namespace App.Models
{
    public enum TipoPao
    {
        Frances,
        Sonho,
        Croissant,
        Bolo,
        PaoDeQueijo,
        Broa
    }

    /// <summary>O que assou e o que sobrou em um dia. O vendido é a diferença.</summary>
    public record Semana(DateTime Dia, int Assou, int Sobrou)
    {
        public int Vendeu => Assou - Sobrou;
    }

    /// <summary>
    /// Um produto na tela: os últimos quatro dias iguais a hoje que têm anotação (do mais antigo
    /// para o mais recente) e a anotação de hoje, se já foi salva.
    /// </summary>
    public record ProdutoFornada(string Id,string Nome, TipoPao Tipo, IReadOnlyList<Semana> Semanas, Semana? Hoje)
    {
        /// <summary>
        /// Média do vendido. Se em algum dos dias não sobrou nada, soma 10%, porque pode ter faltado.
        /// Arredonda para cima. Sem nenhum dia anotado, não há sugestão. O dia de hoje não entra.
        /// </summary>
        public int? AssarHoje
        {
            get
            {
                if (Semanas.Count == 0)
                {
                    return null;
                }

                // Conta só com inteiros, para o arredondamento para cima não errar por fração binária.
                long fator = Semanas.Any(s => s.Sobrou == 0) ? 11 : 10;
                long dividendo = Semanas.Sum(s => (long)s.Vendeu) * fator;
                long divisor = Semanas.Count * 10L;

                return (int)((dividendo + divisor - 1) / divisor);
            }
        }
    }

    /// <summary>Regras para aceitar o que foi digitado em Assei e Sobrou.</summary>
    public static class Anotacao
    {
        public const int MaximoPorDia = 100000;

        /// <summary>Devolve o aviso para mostrar no produto, ou nulo se pode salvar.</summary>
        public static string? Conferir(int? assei, int? sobrou)
        {
            if (assei is null || sobrou is null || assei < 0 || sobrou < 0 || assei > MaximoPorDia || sobrou > MaximoPorDia)
            {
                return $"Preencha Assei e Sobrou com números inteiros de 0 a {MaximoPorDia}.";
            }

            if (sobrou > assei)
            {
                return $"Não pode sobrar mais do que assou: você pôs {sobrou} de sobra e {assei} assados. Nada foi salvo.";
            }

            return null;
        }
    }

    public class FornadaViewModel
    {
        public DateTime Hoje { get; init; }
        public IReadOnlyList<ProdutoFornada> Produtos { get; init; } = Array.Empty<ProdutoFornada>();
        public bool DadosDeExemplo { get; init; }

        // Aviso de um produto, com o que foi digitado.
        public string? ProdutoComAviso { get; init; }
        public string? Aviso { get; init; }
        public int? AsseiDigitado { get; init; }
        public int? SobrouDigitado { get; init; }

        // Aviso da inclusão de produto.
        public string? AvisoInclusao { get; init; }
        public string? Busca { get; init; }
        public IReadOnlyList<ProdutoCadastro> Encontrados { get; init; } = Array.Empty<ProdutoCadastro>();
    }
}
