using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using NetEval.Api.Data;
using NetEval.Api.DTOs;
using NetEval.Api.Models;
using NetEval.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddSingleton<IProductService, ProductService>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
    options.SerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    context.Database.EnsureCreated();
    SeedData.Initialize(context);
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseStaticFiles();
app.UseDefaultFiles();

app.MapGet("/api/products", async (IProductService service, CancellationToken ct) =>
{
    var products = await service.GetAllAsync(ct);
    return Results.Ok(products);
})
.WithName("GetAllProducts")
.WithSummary("Get all products")
.WithDescription("Returns the complete list of available products.")
.Produces<IReadOnlyList<ProductResponse>>(StatusCodes.Status200OK);

app.MapGet("/api/products/{id:int}", (int id, IProductService service) =>
{
    var product = service.GetById(id).Result;

    if (product is null)
        return Results.NotFound();

    var response = new ProductResponse(
        product.Id,
        product.Name,
        product.Price,
        product.Category,
        product.IsAvailable,
        product.CreatedAt);

    return Results.Ok(response);
})
.WithName("GetProductById")
.WithSummary("Get a product by ID")
.WithDescription("Returns a specific product by its ID.")
.Produces<ProductResponse>(StatusCodes.Status200OK)
.Produces(StatusCodes.Status404NotFound);

app.MapPost("/api/products", async (CreateProductRequest request, IProductService service, CancellationToken ct) =>
{
    var product = await service.CreateAsync(request, ct);
    return Results.Created($"/api/products/{product.Id}", product);
})
.WithName("CreateProduct")
.WithSummary("Create a new product")
.WithDescription("Creates a new product and returns the created product.")
.Produces<ProductResponse>(StatusCodes.Status201Created);

app.MapPut("/api/products/{id:int}", async (int id, UpdateProductRequest request, IProductService service, CancellationToken ct) =>
{
    var product = await service.UpdateAsync(id, request, ct);
    if (product is null)
        return Results.NotFound();

    return Results.Ok(product);
})
.WithName("UpdateProduct")
.WithSummary("Update an existing product")
.WithDescription("Updates an existing product by its ID.")
.Produces<ProductResponse>(StatusCodes.Status200OK)
.Produces(StatusCodes.Status404NotFound);

app.MapDelete("/api/products/{id:int}", async (int id, IProductService service, CancellationToken ct) =>
{
    var deleted = await service.DeleteAsync(id, ct);
    if (!deleted)
        return Results.NotFound();

    return Results.NoContent();
})
.WithName("DeleteProduct")
.WithSummary("Delete a product")
.WithDescription("Deletes a product by its ID.")
.Produces(StatusCodes.Status204NoContent)
.Produces(StatusCodes.Status404NotFound);

app.MapGet("/api/products/search", async (string? name, Category? category, IProductService service, CancellationToken ct) =>
{
    var products = await service.SearchAsync(name, category, ct);
    return Results.Ok(products);
})
.WithName("SearchProducts")
.WithSummary("Search products")
.WithDescription("Searches products by name (case-insensitive) and/or category.")
.Produces<IReadOnlyList<ProductResponse>>(StatusCodes.Status200OK);

app.Run();
