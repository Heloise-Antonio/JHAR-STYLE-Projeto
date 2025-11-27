using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjetoFinal_API.Data;
using ProjetoFinal_API.Model;

namespace ProjetoFinal_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PedidoController : ControllerBase
    {
        private readonly Context _context;

        public PedidoController(Context context)
        {
            _context = context;
        }

        // GET: api/Pedido
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Pedido>>> GetPedidos()
        {
            return await _context.Pedidos
                .Include(p => p.Itens)
                .ToListAsync();
        }

        // GET: api/Pedido/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Pedido>> GetPedido(Guid id)
        {
            var pedido = await _context.Pedidos
                .Include(p => p.Itens)
                .FirstOrDefaultAsync(p => p.PedidoId == id);

            if (pedido == null)
                return NotFound();

            return pedido;
        }

        // POST: api/Pedido/finalizar/{carrinhoId}
        [HttpPost("finalizar/{carrinhoId}")]
        public async Task<IActionResult> FinalizarPedido(Guid carrinhoId)
        {
            var carrinho = await _context.Carrinhos
                .Include(c => c.Itens)
                 .ThenInclude(i => i.Produto) 
                .FirstOrDefaultAsync(c => c.CarrinhoId == carrinhoId);

            if (carrinho == null || !carrinho.Itens.Any())
                return BadRequest("Carrinho vazio ou não encontrado.");

            // Cria o pedido
            var pedido = new Pedido
            {
                PedidoId = Guid.NewGuid(),
                Data = DateTime.UtcNow,
                Total = carrinho.Itens.Sum(i => i.PrecoUnitario * i.Quantidade),
                Itens = carrinho.Itens.Select(i => new ItemPedido
                {
                    ItemPedidoId = Guid.NewGuid(),
                    ProdutoId = i.ProdutoId,
                    NomeProduto = i.Produto.nome,   
                    Quantidade = i.Quantidade,
                    Preco = i.Produto.preco,
                    Imagem = i.Produto.Imagem       
                }).ToList()
            };

            _context.Pedidos.Add(pedido);

            // Limpa o carrinho
            _context.ItemCarrinhos.RemoveRange(carrinho.Itens);
            _context.Carrinhos.Remove(carrinho);

            await _context.SaveChangesAsync();

            return Ok(pedido);
        }

        [HttpPost("finalizar-multiplos")]
        public async Task<IActionResult> FinalizarMultiplosCarrinhos()
        {
            // Pega todos os carrinhos que tenham itens
            var carrinhos = await _context.Carrinhos
                .Include(c => c.Itens)
                .ThenInclude(i => i.Produto)
                .Where(c => c.Itens.Any())
                .ToListAsync();

            if (carrinhos == null || !carrinhos.Any())
                return BadRequest("Não há carrinhos com itens para finalizar.");

            // Junta todos os itens de todos os carrinhos
            var todosItens = carrinhos.SelectMany(c => c.Itens).ToList();

            var pedido = new Pedido
            {
                PedidoId = Guid.NewGuid(),
                Data = DateTime.UtcNow,
                Total = todosItens.Sum(i => i.PrecoUnitario * i.Quantidade),
                Itens = todosItens.Select(i => new ItemPedido
                {
                    ItemPedidoId = Guid.NewGuid(),
                    ProdutoId = i.ProdutoId,
                    NomeProduto = i.Produto.nome,
                    Quantidade = i.Quantidade,
                    Preco = i.Produto.preco,
                    Imagem = i.Produto.Imagem
                }).ToList()
            };

            _context.Pedidos.Add(pedido);

            // Limpa todos os carrinhos
            _context.ItemCarrinhos.RemoveRange(todosItens);
            _context.Carrinhos.RemoveRange(carrinhos);

            await _context.SaveChangesAsync();

            return Ok(pedido);
        }

        // DELETE: api/Pedido/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePedido(Guid id)
        {
            var pedido = await _context.Pedidos
                .Include(p => p.Itens)
                .FirstOrDefaultAsync(p => p.PedidoId == id);

            if (pedido == null)
                return NotFound();

            _context.ItemPedidos.RemoveRange(pedido.Itens);
            _context.Pedidos.Remove(pedido);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}

