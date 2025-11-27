namespace ProjetoFinalFront.Model.ViewModels
{
    public class CarrinhoViewModel
    {
        public Guid CarrinhoId { get; set; }

        public string Observacoes { get; set; }
        public DateTime DataHora { get; set; }

        public List<ItemCarrinhoViewModel> Itens { get; set; }

    }
}
