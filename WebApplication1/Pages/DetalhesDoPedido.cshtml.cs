using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Pages
{
    public class DetalhesDoPedidoModel : PageModel
    {
        private readonly AcompanharEntregasContext _context;

        public DetalhesDoPedidoModel(AcompanharEntregasContext context)
        {
            _context = context;
        }

        public Pedido? Pedido { get; set; }
        public IList<ItemPedido> ItensPedido { get; set; } = new List<ItemPedido>();

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            // Carrega o pedido com o cliente
            Pedido = await _context.Pedidos
                .Include(p => p.Cliente)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (Pedido == null)
            {
                return NotFound();
            }

            // Carrega os itens do pedido com os produtos
            ItensPedido = await _context.ItemPedido
                .Include(i => i.Produto)
                .Where(i => i.PedidoId == id)
                .ToListAsync();

            return Page();
        }
    }
}