using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApplication1.Data;
using Microsoft.EntityFrameworkCore;

namespace WebApplication1.Pages
{
    public class IndexModel : PageModel
    {
        private readonly AcompanharEntregasContext _context;

        public IndexModel(AcompanharEntregasContext context)
        {
            _context = context;
        }

        [BindProperty]
        public string Username { get; set; } = string.Empty;

        [BindProperty]
        public string Password { get; set; } = string.Empty;

        [BindProperty]
        public bool RememberMe { get; set; }

        public string? ErrorMessage { get; set; }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            // Busca no banco o cliente com nome e senha iguais
            var cliente = await _context.Clientes
                .FirstOrDefaultAsync(c => c.Nome == Username && c.Password == Password);

            if (cliente == null)
            {
                ErrorMessage = "Usuário ou senha inválidos!";
                return Page(); // volta para a mesma tela
            }

            // Se chegou aqui, login ok
            //redirecionar para a proxima page
            return RedirectToPage("/Compras");
        }
    }
}
