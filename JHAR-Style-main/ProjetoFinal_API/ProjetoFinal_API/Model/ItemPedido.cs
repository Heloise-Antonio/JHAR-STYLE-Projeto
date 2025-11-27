using System.Text.Json.Serialization;

namespace ProjetoFinal_API.Model
{
    public class ItemPedido
    {
        public Guid ItemPedidoId { get; set; }
        public Guid ProdutoId { get; set; }
        public string NomeProduto { get; set; }
        public int Quantidade { get; set; }
        public decimal Preco { get; set; }
        public string Imagem { get; set; }

        // Relação com pedido
        public Guid PedidoId { get; set; }

        [JsonIgnore]
        public Pedido Pedido { get; set; }
    }
}
