using MediatR;
using UserManagerShop.Api.Data;

namespace UserManagerShop.Api.Features.Products.Commands;

public record DeleteProductCommand(int Id) : IRequest<bool>;

public class DeleteProductCommandHandler : IRequestHandler<DeleteProductCommand, bool>
{
    private readonly AppDbContext _db;

    public DeleteProductCommandHandler(AppDbContext db) => _db = db;

    public async Task<bool> Handle(DeleteProductCommand request, CancellationToken ct)
    {
        var product = await _db.Products.FindAsync(new object[] { request.Id }, ct);
        if (product is null)
            return false;

        _db.Products.Remove(product);
        await _db.SaveChangesAsync(ct);
        return true;
    }
}
