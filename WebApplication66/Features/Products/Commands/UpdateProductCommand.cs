using MediatR;
using Microsoft.EntityFrameworkCore;
using UserManagerShop.Api.Data;
using UserManagerShop.Api.DTOs;
using UserManagerShop.Api.Models;

namespace UserManagerShop.Api.Features.Products.Commands;

public record UpdateProductCommand(int Id, UpdateProductDto Dto) : IRequest<(bool Ok, string? Error, Product? Product)>;

public class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommand, (bool Ok, string? Error, Product? Product)>
{
    private readonly AppDbContext _db;

    public UpdateProductCommandHandler(AppDbContext db) => _db = db;

    public async Task<(bool Ok, string? Error, Product? Product)> Handle(UpdateProductCommand request, CancellationToken ct)
    {
        var product = await _db.Products.FirstOrDefaultAsync(p => p.Id == request.Id, ct);
        if (product is null)
            return (false, "Product not found", null);

        var categoryExists = await _db.Categories.AnyAsync(c => c.Id == request.Dto.CategoryId, ct);
        if (!categoryExists)
            return (false, "Category not found", null);

        product.Name = request.Dto.Name.Trim();
        product.Price = request.Dto.Price;
        product.StockQuantity = request.Dto.StockQuantity;
        product.CategoryId = request.Dto.CategoryId;

        await _db.SaveChangesAsync(ct);
        return (true, null, product);
    }
}
