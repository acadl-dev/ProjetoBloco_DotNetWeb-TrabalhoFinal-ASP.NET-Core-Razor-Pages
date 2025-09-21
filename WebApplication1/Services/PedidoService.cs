using WebApplication1.Data;
using WebApplication1.Interfaces;
using WebApplication1.Models;
using Microsoft.EntityFrameworkCore;

namespace WebApplication1.Services
{
    public class PedidoService : IPedidoService
    {
        private readonly AcompanharEntregasContext _context;

        public PedidoService(AcompanharEntregasContext context)
        {
            _context = context;
        }

        public async Task<List<Pedido>> GetAllAsync()
        {
            return await _context.Pedidos
                .Include(c => c.Cliente)
                .ToListAsync();
        }

        public async Task<Pedido?> GetByIdAsync(int id)
        {
            return await _context.Pedidos
                .Include(c => c.Cliente)
                .FirstOrDefaultAsync(c => c.Id == id);
        }
    }
}
