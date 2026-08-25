using NetEval.Api.DTOs;
using NetEval.Api.Models;

namespace NetEval.Api.Services;

public interface IProductService
{
    ValueTask<Product?> GetById(int id);

    Task<IReadOnlyList<ProductResponse>> GetAllAsync(CancellationToken ct);
    Task<ProductResponse> CreateAsync(CreateProductRequest request, CancellationToken ct);
    Task<ProductResponse?> UpdateAsync(int id, UpdateProductRequest request, CancellationToken ct);
    Task<bool> DeleteAsync(int id, CancellationToken ct);

    Task<IReadOnlyList<ProductResponse>> SearchAsync(string? name, Category? category, CancellationToken ct);
}
