namespace ProjetoFinal_API.Model
{
    public class Pedido
    {
        public Guid PedidoId { get; set; }
        public DateTime Data { get; set; }
        public decimal Total { get; set; }

        // Relação com itens do pedido
        public List<ItemPedido> Itens { get; set; } = new();
    }
}
