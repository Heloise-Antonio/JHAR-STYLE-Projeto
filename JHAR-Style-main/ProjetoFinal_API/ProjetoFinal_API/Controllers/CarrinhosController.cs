using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjetoFinal_API.Data;
using ProjetoFinal_API.Model;
using ProjetoFinal_API.Model.InputModels;
using ProjetoFinal_API.Model.ViewModels;

namespace ProjetoFinal_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CarrinhosController : ControllerBase
    {
        private readonly Context _context;

        public CarrinhosController(Context context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CarrinhoViewModel>>> GetCarrinhos()
        {
            var carrinhos = await _context.Carrinhos
                .Include(c => c.Itens)
                .ThenInclude(i => i.Produto)
                .ToListAsync();

            var vm = carrinhos.Select(c => new CarrinhoViewModel
            {
                CarrinhoId = c.CarrinhoId,
                Observacoes = c.Observacoes,
                DataHora = c.DataHora,
                Itens = c.Itens.Select(i => new ItemCarrinhoViewModel
                {
                    ItemCarrinhoId = i.ItemCarrinhoId,
                    CarrinhoId = c.CarrinhoId,
                    ProdutoId = i.ProdutoId,
                    NomeProduto = i.Produto.nome,
                    Imagem = i.Produto.Imagem,
                    Quantidade = i.Quantidade,
                    Preco = i.PrecoUnitario
                }).ToList()
            });

            return Ok(vm);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CarrinhoViewModel>> GetCarrinho(Guid id)
        {
            var carrinho = await _context.Carrinhos
                .Include(c => c.Itens)
                .ThenInclude(i => i.Produto)
                .FirstOrDefaultAsync(c => c.CarrinhoId == id);

            if (carrinho == null)
                return NotFound();

            var vm = new CarrinhoViewModel
            {
                CarrinhoId = carrinho.CarrinhoId,
                Observacoes = carrinho.Observacoes,
                DataHora = carrinho.DataHora,
                Itens = carrinho.Itens.Select(i => new ItemCarrinhoViewModel
                {
                    ItemCarrinhoId = i.ItemCarrinhoId,
                    CarrinhoId = carrinho.CarrinhoId,
                    ProdutoId = i.ProdutoId,
                    NomeProduto = i.Produto.nome,
                    Imagem = i.Produto.Imagem,
                    Quantidade = i.Quantidade,
                    Preco = i.PrecoUnitario
                }).ToList()
            };

            return Ok(vm);
        }

        [HttpPost]
        public async Task<ActionResult<CarrinhoViewModel>> PostCarrinho(CarrinhoInputModel input)
        {
            var carrinho = new Carrinho
            {
                CarrinhoId = Guid.NewGuid(),
                Observacoes = input.Observacoes,
                DataHora = DateTime.Now,
                Itens = new List<ItemCarrinho>()
            };

            foreach (var item in input.Itens)
            {
                var produto = await _context.Produtos.FindAsync(item.ProdutoId);
                if (produto == null) return BadRequest($"Produto {item.ProdutoId} não encontrado.");

                carrinho.Itens.Add(new ItemCarrinho
                {
                    ItemCarrinhoId = Guid.NewGuid(),
                    CarrinhoId = carrinho.CarrinhoId,
                    ProdutoId = produto.ProdutoId,
                    Quantidade = item.Quantidade,
                    PrecoUnitario = produto.preco,
                });
            }

            _context.Carrinhos.Add(carrinho);
            await _context.SaveChangesAsync();

            return await GetCarrinho(carrinho.CarrinhoId);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutCarrinho(Guid id, CarrinhoInputModel input)
        {
            var carrinho = await _context.Carrinhos
                .Include(c => c.Itens)
                .FirstOrDefaultAsync(c => c.CarrinhoId == id);

            if (carrinho == null)
                return NotFound();

            carrinho.Observacoes = input.Observacoes;

            _context.ItemCarrinhos.RemoveRange(carrinho.Itens);
            carrinho.Itens = new List<ItemCarrinho>();

            foreach (var item in input.Itens)
            {
                var produto = await _context.Produtos.FindAsync(item.ProdutoId);
                if (produto == null) return BadRequest($"Produto {item.ProdutoId} não encontrado.");

                carrinho.Itens.Add(new ItemCarrinho
                {
                    ItemCarrinhoId = Guid.NewGuid(),
                    CarrinhoId = carrinho.CarrinhoId,
                    ProdutoId = produto.ProdutoId,
                    Quantidade = item.Quantidade,
                    PrecoUnitario = produto.preco
                });
            }

            await _context.SaveChangesAsync();

            return Ok(await GetCarrinho(carrinho.CarrinhoId));
        }

        [HttpDelete("item/{itemId}")]
        public async Task<IActionResult> DeleteItemCarrinho(Guid itemId)
        {
            var item = await _context.ItemCarrinhos.FindAsync(itemId);
            if (item == null)
                return NotFound();

            _context.ItemCarrinhos.Remove(item);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
