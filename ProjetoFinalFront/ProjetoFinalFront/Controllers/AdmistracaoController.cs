using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjetoFinalFront.Model;
using System.Text;
using System.Text.Json;

namespace ProjetoFinalFront.Controllers
{
    public class AdmistracaoController : Controller
    {
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Index()
        {
            using var client = new HttpClient();
            var json = await client.GetStringAsync("http://localhost:5139/api/Produtos");

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            var produtos = JsonSerializer.Deserialize<List<Produto>>(json, options);

            if (produtos == null)
                produtos = new List<Produto>();

            return View(produtos);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Produto produto)
        {
            using var client = new HttpClient();
            var json = JsonSerializer.Serialize(produto);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            await client.PostAsync("http://localhost:5139/api/Produtos", content);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Edit(Guid produtoId)
        {
            using var client = new HttpClient();
            var json = await client.GetStringAsync($"http://localhost:5139/api/Produtos/{produtoId}");
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
            var produto = JsonSerializer.Deserialize<Produto>(json, options);
            return View(produto);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Produto produto)
        {
            using var client = new HttpClient();
            var json = JsonSerializer.Serialize(produto);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            await client.PutAsync($"http://localhost:5139/api/Produtos/{produto.ProdutoId}", content);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(Guid ProdutoId)
        {
            using var client = new HttpClient();
            var json = await client.GetStringAsync($"http://localhost:5139/api/Produtos/{ProdutoId}");
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
            var produto = JsonSerializer.Deserialize<Produto>(json, options);
            if (produto == null)
                return NotFound();
            return View(produto);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(Guid ProdutoId)
        {
            using var client = new HttpClient();
            var response = await client.DeleteAsync($"http://localhost:5139/api/Produtos/{ProdutoId}");
            return RedirectToAction("Index");
        }
    }
}

