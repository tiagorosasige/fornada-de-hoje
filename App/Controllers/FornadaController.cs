using App.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace App.Controllers
{
    public class FornadaController : Controller
    {
        private const int MaximoNaBusca = 30;

        private readonly IFornadaDados _dados;
        private readonly bool _modoDeExemplo;

        public FornadaController(IFornadaDados dados, IConfiguration configuracao, IWebHostEnvironment ambiente)
        {
            _dados = dados;
            _modoDeExemplo = ambiente.IsDevelopment() && configuracao["DADOS_DE_EXEMPLO"] == "1";
        }

        public IActionResult Index(string? busca)
        {
            busca = busca?.Trim();

            if (busca == null)
            {
                return Tela(new FornadaViewModel());
            }

            if (busca.Length < 2)
            {
                return Tela(new FornadaViewModel { Busca = busca, AvisoInclusao = "Escreva pelo menos 2 letras do nome." });
            }

            // O que passar do tamanho do campo da tela é cortado antes de buscar e de mostrar.
            if (busca.Length > LimitesDaFornada.MaximoDaBusca)
            {
                busca = busca[..LimitesDaFornada.MaximoDaBusca].Trim();
            }

            var encontrados = _dados.Buscar(busca, MaximoNaBusca);

            return Tela(new FornadaViewModel
            {
                Busca = busca,
                Encontrados = encontrados,
                AvisoInclusao = encontrados.Count == 0 ? $"Nenhum produto do cadastro tem \"{busca}\" no nome." : null
            });
        }

        [HttpPost("salvar")]
        public IActionResult Salvar(string? id, int? assei, int? sobrou)
        {
            if (string.IsNullOrEmpty(id) || id.Length > LimitesDaFornada.MaximoDoId)
            {
                return NotFound();
            }

            var aviso = Anotacao.Conferir(assei, sobrou);
            if (aviso != null)
            {
                return Tela(new FornadaViewModel
                {
                    ProdutoComAviso = id,
                    Aviso = aviso,
                    AsseiDigitado = assei,
                    SobrouDigitado = sobrou
                });
            }

            if (!_dados.Salvar(id, new Semana(Brasilia.Hoje, assei!.Value, sobrou!.Value)))
            {
                return NotFound();
            }

            return VoltarPara(id);
        }

        [HttpPost("produto")]
        public IActionResult Incluir(string? id, TipoPao tipo)
        {
            if (string.IsNullOrEmpty(id) || id.Length > LimitesDaFornada.MaximoDoId || !Enum.IsDefined(tipo))
            {
                return Tela(new FornadaViewModel { AvisoInclusao = "Escolha o produto e o desenho." });
            }

            return _dados.Incluir(id, tipo, Brasilia.Hoje) switch
            {
                Inclusao.Incluido => VoltarPara(id),
                Inclusao.JaNaTela => Tela(new FornadaViewModel { AvisoInclusao = "Esse produto já está na tela." }),
                Inclusao.TelaCheia => Tela(new FornadaViewModel { AvisoInclusao = $"A tela já tem {LimitesDaFornada.MaximoNaTela} produtos, que é o máximo." }),
                _ => Tela(new FornadaViewModel { AvisoInclusao = "Esse produto não está no cadastro." })
            };
        }

        [Route("erro")]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        private IActionResult VoltarPara(string id) => RedirectToAction(nameof(Index), null, null, $"p-{id}");

        private IActionResult Tela(FornadaViewModel avisos)
        {
            var hoje = Brasilia.Hoje;

            return View("Index", new FornadaViewModel
            {
                Hoje = hoje,
                Produtos = _dados.Listar(hoje),
                DadosDeExemplo = _modoDeExemplo,
                ProdutoComAviso = avisos.ProdutoComAviso,
                Aviso = avisos.Aviso,
                AsseiDigitado = avisos.AsseiDigitado,
                SobrouDigitado = avisos.SobrouDigitado,
                AvisoInclusao = avisos.AvisoInclusao,
                Busca = avisos.Busca,
                Encontrados = avisos.Encontrados
            });
        }
    }
}
