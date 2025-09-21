using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using WebApplication1.Data;
using WebApplication1.Models;

public class ComprasModel : PageModel
{
    private readonly AcompanharEntregasContext _context;
    private const string CarrinhoSessionKey = "Carrinho";

    public ComprasModel(AcompanharEntregasContext context)
    {
        _context = context;
    }

    [BindProperty]
    public int ProdutoId { get; set; }

    [BindProperty]
    public int Quantidade { get; set; }

    public List<ItemPedido> Carrinho { get; set; } = new();

    public decimal Total => Carrinho.Sum(c => c.PrecoUnitario * c.Quantidade);

    public SelectList ProdutosSelect { get; set; }

    #region Métodos de Sessão
    private List<ItemPedido> GetCarrinho()
    {
        var carrinhoJson = HttpContext.Session.GetString(CarrinhoSessionKey);
        return carrinhoJson == null
            ? new List<ItemPedido>()
            : JsonSerializer.Deserialize<List<ItemPedido>>(carrinhoJson);
    }

    private void SaveCarrinho(List<ItemPedido> carrinho)
    {
        HttpContext.Session.SetString(CarrinhoSessionKey, JsonSerializer.Serialize(carrinho));
    }
    #endregion

    public async Task OnGetAsync()
    {
        Carrinho = GetCarrinho();

        var produtos = await _context.Produtos.ToListAsync();
        ProdutosSelect = new SelectList(
            produtos.Select(p => new
            {
                p.Id,
                NomePreco = $"{p.Nome} - R$ {p.PrecoUnitario:F2}"
            }),
            "Id",
            "NomePreco"
        );
    }

    public async Task<IActionResult> OnPostAddItemAsync()
    {
        var carrinho = GetCarrinho();

        var produto = await _context.Produtos.FindAsync(ProdutoId);
        if (produto != null)
        {
            carrinho.Add(new ItemPedido
            {
                ProdutoId = produto.Id,
                Produto = produto,
                Quantidade = Quantidade,
                PrecoUnitario = produto.PrecoUnitario
            });
        }

        SaveCarrinho(carrinho);
        Carrinho = carrinho;

        var produtos = await _context.Produtos.ToListAsync();
        ProdutosSelect = new SelectList(
            produtos.Select(p => new
            {
                p.Id,
                NomePreco = $"{p.Nome} - R$ {p.PrecoUnitario:F2}"
            }),
            "Id",
            "NomePreco"
        );

        return Page();
    }

    public async Task<IActionResult> OnPostFinalizarAsync()
    {
        // Recupera o carrinho da sessão
        Carrinho = GetCarrinho();

        if (Carrinho.Count == 0)
        {
            // Nenhum item no carrinho, redireciona ou mostra mensagem
            ModelState.AddModelError(string.Empty, "O carrinho está vazio.");
            return Page();
        }

        // Cria o pedido
        var pedido = new Pedido
        {
            Status = "Em processamento",
            DataCriacao = DateTime.Now,
            ClienteId = 1, // aqui você pode substituir pelo ID real do cliente logado
            ValorTotal = Carrinho.Sum(c => c.PrecoUnitario * c.Quantidade)
        };

        _context.Pedidos.Add(pedido);
        await _context.SaveChangesAsync(); // salva para gerar o ID do pedido

        // Cria os itens do pedido
        foreach (var item in Carrinho)
        {
            var novoItem = new ItemPedido
            {
                ProdutoId = item.ProdutoId,
                PedidoId = pedido.Id,
                Quantidade = item.Quantidade,
                PrecoUnitario = item.PrecoUnitario
            };
            _context.ItemPedido.Add(novoItem);
        }


        await _context.SaveChangesAsync();

        // Limpar carrinho da sessão
        HttpContext.Session.Remove(CarrinhoSessionKey);

        // Redireciona para página de visualização do pedido
        return RedirectToPage("/ListaPedidos", new { id = pedido.Id });
    }


    public async Task<JsonResult> OnPostAddItemAjaxAsync([FromBody] ItemPedido item)
    {
        var carrinho = GetCarrinho();

        var produto = await _context.Produtos.FindAsync(item.ProdutoId);
        if (produto != null)
        {
            carrinho.Add(new ItemPedido
            {
                ProdutoId = produto.Id,
                Produto = produto,
                Quantidade = item.Quantidade,
                PrecoUnitario = produto.PrecoUnitario
            });
        }

        SaveCarrinho(carrinho);

        return new JsonResult(new
        {
            success = true,
            carrinho = carrinho.Select(c => new
            {
                c.Produto.Nome,
                c.Quantidade,
                c.PrecoUnitario,
                Subtotal = c.PrecoUnitario * c.Quantidade
            }),
            total = carrinho.Sum(c => c.PrecoUnitario * c.Quantidade)
        });
    }
}
