using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class ItemPedido
    {
        public int Id { get; set; }
        public int Quantidade { get; set; }
        public decimal PrecoUnitario { get; set; }

        // Relação com Cliente
        [Required(ErrorMessage = "Cliente é obrigatório")]
        public int PedidoId { get; set; }
        public int ProdutoId { get; set; }
        public Pedido Pedido { get; set; }
        public Produto Produto { get; set; }
    }
}
