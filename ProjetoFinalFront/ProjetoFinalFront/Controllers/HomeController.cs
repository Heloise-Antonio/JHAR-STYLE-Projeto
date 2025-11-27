using Microsoft.AspNetCore.Mvc;
using ProjetoFinalFront.Model.ViewModels;
using ProjetoFinalFront.Model;
using ProjetoFinalFront.Models;
using System.Diagnostics;
using System.Text.Json;
using ProjetoFinalFront.Model.InputModels;

namespace ProjetoFinalFront.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            using var client = new HttpClient();
            var json = await client.GetStringAsync("http://localhost:5139/api/Produtos");

            var produtos = JsonSerializer.Deserialize<List<Produto>>(json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return View(produtos ?? new List<Produto>());
        }

        public IActionResult Privacy()
        {
            return View();
        }

       

        public async Task<IActionResult> Carrinho()
        {
            using var client = new HttpClient();

            var json = await client.GetStringAsync("http://localhost:5139/api/Carrinhos");
            var carrinhos = JsonSerializer.Deserialize<List<CarrinhoViewModel>>(json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            if (carrinhos == null || !carrinhos.Any())
                return View(new List<ItemCarrinhoViewModel>());

            // Pega todos os itens de todos os carrinhos
            var itens = carrinhos.SelectMany(c => c.Itens).ToList();

            return View(itens);
        }

        [HttpPost]
        public async Task<IActionResult> AdicionarCarrinho(Guid produtoId, int quantidade)
        {
            using var client = new HttpClient();

            var novoItem = new
            {
                Observacoes = "",
                Itens = new[]
                {
            new { ProdutoId = produtoId, Quantidade = quantidade }
        }
            };

            await client.PostAsJsonAsync("http://localhost:5139/api/Carrinhos", novoItem);

            return RedirectToAction("Carrinho");
        }

        [HttpPost]
        public async Task<IActionResult> RemoverCarrinho(Guid itemCarrinhoId)
        {
            using var client = new HttpClient();
            await client.DeleteAsync($"http://localhost:5139/api/Carrinhos/item/{itemCarrinhoId}");
            return RedirectToAction("Carrinho");
        }

        [HttpPost]
        public async Task<IActionResult> LimparCarrinho()
        {
            using var client = new HttpClient();

            // Pega todos os carrinhos
            var json = await client.GetStringAsync("http://localhost:5139/api/Carrinhos");
            var carrinhos = JsonSerializer.Deserialize<List<CarrinhoViewModel>>(json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            if (carrinhos != null)
            {
                foreach (var c in carrinhos)
                {
                    // Para cada item do carrinho, chama o endpoint de remover item
                    if (c.Itens != null)
                    {
                        foreach (var item in c.Itens)
                        {
                            await client.DeleteAsync($"http://localhost:5139/api/Carrinhos/item/{item.ItemCarrinhoId}");
                        }
                    }
                }
            }

            return RedirectToAction("Carrinho");
        }

        public IActionResult Produtos()
        {
            return View();
        }

        public async Task<IActionResult> Detalhes(Guid id)
        {
            using var client = new HttpClient();
            var json = await client.GetStringAsync($"http://localhost:5139/api/Produtos/{id}");

            var produto = JsonSerializer.Deserialize<ProdutoViewModel>(json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return View(produto);
        }

        [HttpPost]
        public async Task<IActionResult> FinalizarCompra()
        {
            using var client = new HttpClient();

            var response = await client.PostAsync("http://localhost:5139/api/Pedido/finalizar-multiplos", null);

            if (!response.IsSuccessStatusCode)
            {
                TempData["Erro"] = "Não foi possível finalizar a compra.";
                return RedirectToAction("Carrinho");
            }

            var jsonPedido = await response.Content.ReadAsStringAsync();
            var pedido = JsonSerializer.Deserialize<Pedido>(jsonPedido,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return View("FinalizarCompra", pedido);
        }

        public async Task<IActionResult> ProdutosAcademia()
        {
            using var client = new HttpClient();
            var json = await client.GetStringAsync("http://localhost:5139/api/Produtos/categoria/cf4041cb-2c25-494b-afdd-e4d9990b0aa3");

            var produtos = JsonSerializer.Deserialize<List<ProdutoViewModel>>(json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return View(produtos);
        }

        public async Task<IActionResult> ProdutosFutebol()
        {
            using var client = new HttpClient();
            var json = await client.GetStringAsync("http://localhost:5139/api/Produtos/categoria/1baf5a7c-4524-43dd-b9a2-0961eef7d96d");

            var produtos = JsonSerializer.Deserialize<List<ProdutoViewModel>>(json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return View(produtos);
        }

        public async Task<IActionResult> ProdutosCorrida()
        {
            using var client = new HttpClient();
            var json = await client.GetStringAsync("http://localhost:5139/api/Produtos/categoria/0d923fe7-f7e8-4fb3-8160-51f11b80ea94");

            var produtos = JsonSerializer.Deserialize<List<ProdutoViewModel>>(json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return View(produtos);
        }

        public async Task<IActionResult> ProdutosBeachTenis()
        {
            using var client = new HttpClient();
            var json = await client.GetStringAsync("http://localhost:5139/api/Produtos/categoria/b74b0fa4-4d76-494b-b541-80688127f563");

            var produtos = JsonSerializer.Deserialize<List<ProdutoViewModel>>(json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return View(produtos);
        }

        public async Task<IActionResult> ProdutosNatacao()
        {
            using var client = new HttpClient();
            var json = await client.GetStringAsync("http://localhost:5139/api/Produtos/categoria/2aedb57d-93b9-42b8-a869-a82e465a8095");

            var produtos = JsonSerializer.Deserialize<List<ProdutoViewModel>>(json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return View(produtos);
        }


        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
