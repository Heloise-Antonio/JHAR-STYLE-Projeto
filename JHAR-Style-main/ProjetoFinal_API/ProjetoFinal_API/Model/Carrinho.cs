namespace ProjetoFinal_API.Model
{
    public class Carrinho
    {
        public Guid CarrinhoId { get; set; }
        public DateTime DataHora { get; set; } = DateTime.Now;

        public string? Observacoes { get; set; }

        public ICollection<ItemCarrinho> Itens { get; set; }
    }
}
