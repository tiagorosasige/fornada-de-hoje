namespace App.Models
{
    /// <summary>Um produto do cadastro, só o que a tela precisa.</summary>
    public record ProdutoCadastro(string Id, string Nome);

    public enum Inclusao
    {
        Incluido,
        JaNaTela,
        NaoEncontrado,
        TelaCheia
    }

    public static class LimitesDaFornada
    {
        /// <summary>Quantos produtos cabem na tela. Acima disso a inclusão é recusada.</summary>
        public const int MaximoNaTela = 60;

        /// <summary>Tamanho máximo do texto da busca no cadastro.</summary>
        public const int MaximoDaBusca = 60;

        /// <summary>Tamanho máximo de um Id de produto vindo da tela.</summary>
        public const int MaximoDoId = 24;
    }

    public interface IFornadaDados
    {
        /// <summary>Os produtos que estão na tela, com as anotações que interessam para o dia.</summary>
        IReadOnlyList<ProdutoFornada> Listar(DateTime hoje);

        /// <summary>Procura no cadastro de produtos pelo nome. Só leitura.</summary>
        IReadOnlyList<ProdutoCadastro> Buscar(string texto, int limite);

        /// <summary>Grava ou corrige a anotação do dia. Devolve falso se o produto não está na tela.</summary>
        bool Salvar(string produtoId, Semana anotacao);

        /// <summary>Põe na tela um produto do cadastro, até o máximo de LimitesDaFornada.MaximoNaTela.</summary>
        Inclusao Incluir(string produtoId, TipoPao tipo, DateTime hoje);
    }
}
