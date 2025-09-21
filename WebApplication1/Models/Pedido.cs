using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class Pedido
    {
        public int Id { get; set; }
        public string Status { get; set; }
        public DateTime? DataCriacao { get; set; }
        public decimal ValorTotal { get; set; }

        // Relação com Cliente
        [Required(ErrorMessage = "Cliente é obrigatório")]
        public int ClienteId { get; set; }
        public Cliente Cliente { get; set; }
    }
}
