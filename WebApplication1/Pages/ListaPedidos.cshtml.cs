using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Pages
{
    public class ListaPedidosModel : PageModel
    {
        private readonly AcompanharEntregasContext _context;

        public ListaPedidosModel(AcompanharEntregasContext context)
        {
            _context = context;
        }

        // Lista de pedidos recentes exibidos na tabela
        public IList<Pedido> PedidosRecentes { get; set; } = new List<Pedido>();
        // Estatísticas exibidas nos cards
        public PedidosStats Stats { get; set; } = new();

        [TempData]
        public string StatusMessage { get; set; }

        public async Task OnGetAsync()
        {
            // Carrega todos os pedidos incluindo o cliente
            var pedidos = await _context.Pedidos
                                        .Include(p => p.Cliente)
                                        .OrderByDescending(p => p.DataCriacao)
                                        .ToListAsync();
            PedidosRecentes = pedidos.Take(10).ToList(); // últimos 10 pedidos
            // Estatísticas gerais
            Stats.TotalPedidos = pedidos.Count;
            Stats.EmTransito = pedidos.Count(p => p.Status == "Em Trânsito");
            Stats.Entregues = pedidos.Count(p => p.Status == "Entregue");
            Stats.ValorTotal = pedidos.Sum(p => p.ValorTotal);
        }

        public async Task<IActionResult> OnPostExcluirAsync(int id)
        {
            var pedido = await _context.Pedidos.FindAsync(id);

            if (pedido == null)
            {
                StatusMessage = "Pedido não encontrado.";
                return RedirectToPage();
            }

            try
            {
                // Primeiro, excluir os itens do pedido
                var itensPedido = await _context.ItemPedido
                    .Where(i => i.PedidoId == id)
                    .ToListAsync();

                _context.ItemPedido.RemoveRange(itensPedido);

                // Depois, excluir o pedido
                _context.Pedidos.Remove(pedido);

                await _context.SaveChangesAsync();

                StatusMessage = $"Pedido #{id} excluído com sucesso!";
            }
            catch (Exception ex)
            {
                StatusMessage = "Erro ao excluir o pedido. Tente novamente.";
                // Log do erro se necessário
            }

            return RedirectToPage();
        }
    }

    // Novo modelo para detalhes do pedido
    public class DetalhesPedidoModel : PageModel
    {
        private readonly AcompanharEntregasContext _context;
        public DetalhesPedidoModel(AcompanharEntregasContext context)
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
            // Carrega os itens do pedido
            ItensPedido = await _context.ItemPedido
                .Include(i => i.Produto)
                .Where(i => i.PedidoId == id)
                .ToListAsync();
            return Page();
        }
    }

    // Classe auxiliar para estatísticas
    public class PedidosStats
    {
        public int TotalPedidos { get; set; }
        public int EmTransito { get; set; }
        public int Entregues { get; set; }
        public decimal ValorTotal { get; set; }
    }
}