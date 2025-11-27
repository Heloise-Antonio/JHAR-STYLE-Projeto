namespace ProjetoFinalFront.Model.ViewModels
{
    public class ItemCarrinhoViewModel
    {
        public Guid ItemCarrinhoId { get; set; }
        public Guid CarrinhoId { get; set; }
        public Guid ProdutoId { get; set; }
        public int Quantidade { get; set; }

        public string NomeProduto { get; set; }
        public decimal Preco { get; set; }
        public string Imagem { get; set; }
        public string Tamanho { get; set; }
    }
}
