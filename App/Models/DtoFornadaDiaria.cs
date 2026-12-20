using System.Security.Cryptography;
using System.Text;
using VendaERP.Core;

namespace App.Models
{
    /// <summary>
    /// Coleção própria do app (o nome da coleção é o nome da classe): um registro por produto e por dia.
    /// </summary>
    public class DtoFornadaDiaria : Entity
    {
        /// <summary>Id do produto no cadastro do ERP.</summary>
        public string ProdutoID { get; set; } = "";

        /// <summary>Dia no horário de Brasília, como texto "yyyy-MM-dd", para o fuso não mudar a data.</summary>
        public string Dia { get; set; } = "";

        public int? Assou { get; set; }

        public int? Sobrou { get; set; }

        /// <summary>Desenho do pão. Só o registro do dia em que o produto entrou na tela tem valor.</summary>
        public string? Desenho { get; set; }

        // O _id sai do produto e do dia: o próprio banco impede dois registros para o mesmo par.
        public static string IdDoDia(string produtoId, string dia)
        {
            var hash = SHA256.HashData(Encoding.UTF8.GetBytes($"{produtoId}|{dia}"));
            return Convert.ToHexString(hash, 0, 12).ToLowerInvariant();
        }
    }
}
