using MediatR;
using Microsoft.AspNetCore.Mvc;
using UserManagerShop.Api.DTOs;
using UserManagerShop.Api.Features.Products.Commands;
using UserManagerShop.Api.Features.Products.Queries;

namespace UserManagerShop.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ProductsController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int? categoryId, CancellationToken ct) =>
        Ok(await _mediator.Send(new GetProductsQuery(categoryId), ct));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken ct)
    {
        var product = await _mediator.Send(new GetProductByIdQuery(id), ct);
        return product is null ? NotFound() : Ok(product);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateProductDto dto, CancellationToken ct)
    {
        var (ok, error, product) = await _mediator.Send(new CreateProductCommand(dto), ct);
        if (!ok) return BadRequest(error);

        return CreatedAtAction(nameof(GetById), new { id = product!.Id }, product);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateProductDto dto, CancellationToken ct)
    {
        var (ok, error, product) = await _mediator.Send(new UpdateProductCommand(id, dto), ct);
        if (!ok)
            return error == "Product not found" ? NotFound(error) : BadRequest(error);

        return Ok(product);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var deleted = await _mediator.Send(new DeleteProductCommand(id), ct);
        return deleted ? NoContent() : NotFound();
    }
}
