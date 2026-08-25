using Microsoft.AspNetCore.Mvc.RazorPages;
using NetEval.Api.DTOs;
using NetEval.Api.Services;

namespace NetEval.Api.Pages.Products;

public class IndexModel : PageModel
{
    private readonly IProductService _productService;

    public IReadOnlyList<ProductResponse> Products { get; set; } = Array.Empty<ProductResponse>();
    public string? ErrorMessage { get; set; }

    public IndexModel(IProductService productService)
    {
        _productService = productService;
    }

    public async Task OnGetAsync(CancellationToken ct)
    {
        try
        {
            Products = await _productService.GetAllAsync(ct);
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Error loading products: {ex.Message}";
        }
    }
}
