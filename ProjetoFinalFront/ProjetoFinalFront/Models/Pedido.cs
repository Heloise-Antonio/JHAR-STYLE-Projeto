namespace ProjetoFinalFront.Model
{
    public class Pedido
    {
        public Guid PedidoId { get; set; }
        public DateTime Data { get; set; }
        public decimal Total { get; set; }
        public string tamanho { get; set; }

        // Relação com itens do pedido
        public List<ItemPedido> Itens { get; set; } = new();
    }
}
