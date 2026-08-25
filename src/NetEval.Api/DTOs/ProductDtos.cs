using System.ComponentModel.DataAnnotations;
using NetEval.Api.Models;

namespace NetEval.Api.DTOs;

/// <summary>
/// A product returned by the API.
/// </summary>
public sealed record ProductResponse(
    int Id,
    string Name,
    decimal Price,
    Category Category,
    bool IsAvailable,
    DateTimeOffset CreatedAt);

/// <summary>
/// Payload to create a new product.
/// </summary>
public sealed record CreateProductRequest
{
    [Required(ErrorMessage = "The name is required.")]
    [MaxLength(200, ErrorMessage = "The name cannot exceed 200 characters.")]
    public required string Name { get; init; }

    [Required(ErrorMessage = "The price is required.")]
    [Range(0.01, 999999.99, ErrorMessage = "The price must be between 0.01 and 999999.99.")]
    public required decimal Price { get; init; }

    public Category Category { get; init; }

    public bool IsAvailable { get; init; } = true;
}

/// <summary>
/// Payload to update an existing product.
/// </summary>
public sealed record UpdateProductRequest
{
    [Required(ErrorMessage = "The name is required.")]
    [MaxLength(200, ErrorMessage = "The name cannot exceed 200 characters.")]
    public required string Name { get; init; }

    [Required(ErrorMessage = "The price is required.")]
    [Range(0.01, 999999.99, ErrorMessage = "The price must be between 0.01 and 999999.99.")]
    public required decimal Price { get; init; }

    public Category Category { get; init; }

    public bool IsAvailable { get; init; }
}

/// <summary>
/// Paginated product list response.
/// </summary>
public sealed record ProductListResponse(
    IReadOnlyList<ProductResponse> Products,
    int TotalCount,
    int Page,
    int PageSize);
