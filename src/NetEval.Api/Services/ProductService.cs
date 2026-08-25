using Microsoft.EntityFrameworkCore;
using NetEval.Api.Data;
using NetEval.Api.DTOs;
using NetEval.Api.Models;

namespace NetEval.Api.Services;

public class ProductService : IProductService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly List<ProductResponse> _createdProducts = new();

    public ProductService(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    public ValueTask<Product?> GetById(int id)
    {
        var scope = _scopeFactory.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        return context.Products.FindAsync(id);
    }

    public async Task<IReadOnlyList<ProductResponse>> GetAllAsync(CancellationToken ct)
    {
        using var scope = _scopeFactory.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var products = await context.Products.ToListAsync(ct);

        var dbResponses = products.Select(p => new ProductResponse(
            p.Id,
            p.Name,
            p.Price,
            p.Category,
            p.IsAvailable,
            p.CreatedAt)).ToList();

        return dbResponses.Concat(_createdProducts).ToList();
    }

    public async Task<ProductResponse> CreateAsync(CreateProductRequest request, CancellationToken ct)
    {
        using var scope = _scopeFactory.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var product = new Product
        {
            Name = request.Name,
            Price = request.Price,
            Category = request.Category,
            IsAvailable = request.IsAvailable,
            CreatedAt = DateTimeOffset.UtcNow
        };

        context.Products.Add(product);
        await context.SaveChangesAsync(ct);

        var response = new ProductResponse(
            product.Id,
            product.Name,
            product.Price,
            product.Category,
            product.IsAvailable,
            product.CreatedAt);

        _createdProducts.Add(response);

        return response;
    }

    public async Task<ProductResponse?> UpdateAsync(int id, UpdateProductRequest request, CancellationToken ct)
    {
        using var scope = _scopeFactory.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var product = await context.Products.FindAsync(id, ct);
        if (product is null)
            return null;

        product.Name = request.Name;
        product.Price = request.Price;
        product.Category = request.Category;
        product.IsAvailable = request.IsAvailable;

        await context.SaveChangesAsync(ct);

        return new ProductResponse(
            product.Id,
            product.Name,
            product.Price,
            product.Category,
            product.IsAvailable,
            product.CreatedAt);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct)
    {
        using var scope = _scopeFactory.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var product = await context.Products.FindAsync(id, ct);
        if (product is null)
            return false;

        context.Products.Remove(product);
        await context.SaveChangesAsync(ct);

        return true;
    }

    public async Task<IReadOnlyList<ProductResponse>> SearchAsync(string? name, Category? category, CancellationToken ct)
    {
        using var scope = _scopeFactory.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var query = context.Products.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(name))
            query = query.Where(p => p.Name.Contains(name));

        if (category.HasValue)
            query = query.Where(p => p.Category == category.Value);

        var products = query.ToList();

        return products.Select(p => new ProductResponse(
            p.Id,
            p.Name,
            p.Price,
            p.Category,
            p.IsAvailable,
            p.CreatedAt)).ToList();
    }
}
