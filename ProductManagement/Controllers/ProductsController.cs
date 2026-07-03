using MediatR;
using Microsoft.AspNetCore.Mvc;
using ProductManagement.Application.Products.Commands.AddToStock;
using ProductManagement.Application.Products.Commands.Create;
using ProductManagement.Application.Products.Commands.DecrementStock;
using ProductManagement.Application.Products.Commands.Delete;
using ProductManagement.Application.Products.Commands.Update;
using ProductManagement.Application.Products.Queries;
using ProductManagement.Application.Products.Queries.GetProductById;
using ProductManagement.Application.Products.Queries.GetProducts;
using ProductManagement.Application.Products.Queries.GetProductsByName;
using ProductManagement.Application.Products.Queries.GetProductsByStockLevel;

namespace ProductManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ProductsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<GetProductDto>> GetProduct(int id)
    {
        var query = new GetProductByIdQuery(id);
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<GetProductDto>>> GetProducts()
    {
        var query = new GetProductsQuery();
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<CreateProductResponseDto>> CreateProduct(CreateProductRequestDto command)
    {
        var result = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetProduct), new { id = result.Id }, result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateProductRequestDto request)
    {
        if (id != request.Id)
        {
            return BadRequest(new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Bad Request",
                Detail = "The Product ID in the URL does not match the ID provided in the request body."
            });
        }

        var isUpdated = await _mediator.Send(request);

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var command = new DeleteProductCommand(id);

        var isDeleted = await _mediator.Send(command);

        return NoContent();
    }

    [HttpPost("{id}/decrement-stock/{quantity}")]
    public async Task<ActionResult> DecrementStock(int id, int quantity)
    {
        var result = await _mediator.Send(new DecrementStockRequestDto { Id = id, StockQuantity = quantity});

        return Ok();
    }

    [HttpPost("{id}/add-to-stock/{quantity}")]
    public async Task<ActionResult> AddToStock(int id, int quantity)
    {
        var result = await _mediator.Send(new AddToStockRequestDto { Id = id, StockQuantity = quantity });

        return Ok();
    }

    [HttpGet("search")]
    public async Task<ActionResult<IEnumerable<GetProductDto>>> GetProductByName([FromQuery] string? name, [FromQuery] string? productIdentifier)
    {
        var query = new GetProductsByNameQuery(name, productIdentifier);
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpGet("stock-level")]
    public async Task<ActionResult<GetProductDto>> GetProductsByStockRange([FromQuery] int minStock, int maxStock)
    {
        var query = new GetProductsByStockLevelQuery(minStock, maxStock);
        var result = await _mediator.Send(query);
        return Ok(result);
    }
}
