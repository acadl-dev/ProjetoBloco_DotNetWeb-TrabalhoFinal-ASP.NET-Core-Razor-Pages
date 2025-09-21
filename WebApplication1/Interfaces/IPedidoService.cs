using WebApplication1.Models;

namespace WebApplication1.Interfaces
{
    public interface IPedidoService
    {

        Task<List<Pedido>> GetAllAsync();
        Task<Pedido?> GetByIdAsync(int id);
    }
}
