using MediatR;
using Microsoft.EntityFrameworkCore;
using UserManagerShop.Api.Data;
using UserManagerShop.Api.Models;

namespace UserManagerShop.Api.Features.Products.Queries;

public record GetProductsQuery(int? CategoryId = null) : IRequest<List<Product>>;

public class GetProductsQueryHandler : IRequestHandler<GetProductsQuery, List<Product>>
{
    private readonly AppDbContext _db;

    public GetProductsQueryHandler(AppDbContext db) => _db = db;

    public async Task<List<Product>> Handle(GetProductsQuery request, CancellationToken ct)
    {
        var query = _db.Products.AsNoTracking().Include(p => p.Category).AsQueryable();

        if (request.CategoryId.HasValue)
            query = query.Where(p => p.CategoryId == request.CategoryId.Value);

        return await query.OrderBy(p => p.Name).ToListAsync(ct);
    }
}
