using System.Security.Cryptography.Pkcs;

namespace ProjetoFinal_API.Model.InputModels
{
    public class CarrinhoInputModel
    {
        public string? Observacoes { get; set; }
        public List<ItemCarrinhoInputModel> Itens { get; set; }
    }
}
