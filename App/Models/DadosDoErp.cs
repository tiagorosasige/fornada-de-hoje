using MongoDB.Bson;
using MongoDB.Driver;
using System.Globalization;
using System.Text.RegularExpressions;
using VendaERP.Core;
using VendaERP.Core.Models;

namespace App.Models
{
    /// <summary>
    /// Dados no banco do ERP. O cadastro de produtos é só lido; a escrita é toda na coleção do app.
    /// A gravação vai direto pela Collection, porque Add e Update dos repositórios do Core não gravam.
    /// </summary>
    public class DadosDoErp : IFornadaDados
    {
        private readonly DBAccess _db;

        public DadosDoErp(DBAccess db)
        {
            _db = db;
        }

        private IMongoCollection<DtoFornadaDiaria> Diario => _db.GetRepositoryFromType<DtoFornadaDiaria>().Collection;

        private IMongoCollection<DtoProduto> Cadastro => _db._repositoryProduto.Collection;

        public IReadOnlyList<ProdutoFornada> Listar(DateTime hoje)
        {
            var dias = new[] { 28, 21, 14, 7, 0 }.Select(n => Texto(hoje.AddDays(-n))).ToList();

            // As anotações dos cinco dias, mais os registros de inclusão, que dizem quem está na tela.
            var filtro = Builders<DtoFornadaDiaria>.Filter;
            var registros = Diario
                .Find(filtro.In(r => r.Dia, dias) | filtro.Ne(r => r.Desenho, null))
                .ToList();

            var desenhos = registros
                .Where(r => r.Desenho != null)
                .GroupBy(r => r.ProdutoID)
                .ToDictionary(g => g.Key, g => g.First().Desenho);

            var anotacoes = registros
                .Where(r => r.Assou != null && r.Sobrou != null)
                .ToDictionary(r => (r.ProdutoID, r.Dia));

            var ids = desenhos.Keys.ToList();
            var produtos = Cadastro
                .Find(Builders<DtoProduto>.Filter.In(p => p.Id, ids))
                .Project(p => new { p.Id, p.Nome })
                .ToList();

            Semana? Anotacao(string produtoId, DateTime dia) =>
                anotacoes.TryGetValue((produtoId, Texto(dia)), out var r)
                    ? new Semana(dia, r.Assou!.Value, r.Sobrou!.Value)
                    : null;

            return produtos
                .OrderBy(p => p.Nome, StringComparer.CurrentCultureIgnoreCase)
                .Select(p => new ProdutoFornada(
                    p.Id,
                    p.Nome,
                    Enum.TryParse<TipoPao>(desenhos[p.Id], out var tipo) ? tipo : TipoPao.Frances,
                    new[] { 28, 21, 14, 7 }
                        .Select(n => Anotacao(p.Id, hoje.AddDays(-n)))
                        .OfType<Semana>()
                        .ToList(),
                    Anotacao(p.Id, hoje)))
                .ToList();
        }

        public IReadOnlyList<ProdutoCadastro> Buscar(string texto, int limite)
        {
            // O ERP marca quem saiu de uso em CadastroInativo; o campo Ativo do modelo não é preenchido.
            var filtro = Builders<DtoProduto>.Filter;
            var nome = new BsonRegularExpression(Regex.Escape(texto), "i");

            return Cadastro
                .Find(filtro.Regex(p => p.Nome, nome) & filtro.Ne("CadastroInativo", true))
                .SortBy(p => p.Nome)
                .Limit(limite)
                .Project(p => new { p.Id, p.Nome })
                .ToList()
                .Select(p => new ProdutoCadastro(p.Id, p.Nome))
                .ToList();
        }

        public bool Salvar(string produtoId, Semana anotacao)
        {
            if (!NaTela(produtoId))
            {
                return false;
            }

            // Set troca o número: salvar de novo no mesmo dia corrige, não soma.
            Gravar(produtoId, anotacao.Dia, Builders<DtoFornadaDiaria>.Update
                .Set(r => r.Assou, anotacao.Assou)
                .Set(r => r.Sobrou, anotacao.Sobrou));

            return true;
        }

        public Inclusao Incluir(string produtoId, TipoPao tipo, DateTime hoje)
        {
            if (!ObjectId.TryParse(produtoId, out _) || !Cadastro.Find(Builders<DtoProduto>.Filter.Eq(p => p.Id, produtoId) & Builders<DtoProduto>.Filter.Ne("CadastroInativo", true)).Any())
            {
                return Inclusao.NaoEncontrado;
            }

            if (NaTela(produtoId))
            {
                return Inclusao.JaNaTela;
            }

            Gravar(produtoId, hoje, Builders<DtoFornadaDiaria>.Update.Set(r => r.Desenho, tipo.ToString()));
            return Inclusao.Incluido;
        }

        private bool NaTela(string produtoId) =>
            Diario.Find(r => r.ProdutoID == produtoId && r.Desenho != null).Any();

        private void Gravar(string produtoId, DateTime dia, UpdateDefinition<DtoFornadaDiaria> mudanca)
        {
            var texto = Texto(dia);
            var id = DtoFornadaDiaria.IdDoDia(produtoId, texto);

            Diario.UpdateOne(
                r => r.Id == id,
                Builders<DtoFornadaDiaria>.Update.Combine(
                    mudanca,
                    Builders<DtoFornadaDiaria>.Update
                        .SetOnInsert(r => r.ProdutoID, produtoId)
                        .SetOnInsert(r => r.Dia, texto)),
                new UpdateOptions { IsUpsert = true });
        }

        private static string Texto(DateTime dia) => dia.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
    }
}
