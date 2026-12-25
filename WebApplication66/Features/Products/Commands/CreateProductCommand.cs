using MediatR;
using Microsoft.EntityFrameworkCore;
using UserManagerShop.Api.Data;
using UserManagerShop.Api.DTOs;
using UserManagerShop.Api.Models;

namespace UserManagerShop.Api.Features.Products.Commands;

public record CreateProductCommand(CreateProductDto Dto) : IRequest<(bool Ok, string? Error, Product? Product)>;

public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, (bool Ok, string? Error, Product? Product)>
{
    private readonly AppDbContext _db;

    public CreateProductCommandHandler(AppDbContext db) => _db = db;

    public async Task<(bool Ok, string? Error, Product? Product)> Handle(CreateProductCommand request, CancellationToken ct)
    {
        var categoryExists = await _db.Categories.AnyAsync(c => c.Id == request.Dto.CategoryId, ct);
        if (!categoryExists)
            return (false, "Category not found", null);

        var product = new Product
        {
            Name = request.Dto.Name.Trim(),
            Price = request.Dto.Price,
            StockQuantity = request.Dto.StockQuantity,
            CategoryId = request.Dto.CategoryId
        };

        _db.Products.Add(product);
        await _db.SaveChangesAsync(ct);

        return (true, null, product);
    }
}
