using MediatR;
using Microsoft.EntityFrameworkCore;
using UserManagerShop.Api.Data;
using UserManagerShop.Api.Models;

namespace UserManagerShop.Api.Features.Products.Queries;

public record GetProductByIdQuery(int Id) : IRequest<Product?>;

public class GetProductByIdQueryHandler : IRequestHandler<GetProductByIdQuery, Product?>
{
    private readonly AppDbContext _db;

    public GetProductByIdQueryHandler(AppDbContext db) => _db = db;

    public Task<Product?> Handle(GetProductByIdQuery request, CancellationToken ct) =>
        _db.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Id == request.Id, ct);
}
