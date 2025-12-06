using MediatR;
using Microsoft.AspNetCore.Mvc;
using HexagonalSample.Application.CQRS.Commands.ProductCommands;
using HexagonalSample.Application.CQRS.Queries.ProductQueries;
using HexagonalSample.Application.CQRS.Results.ProductResults;

namespace HexagonalSample.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductController : ControllerBase
{
    private readonly IMediator _mediator;

    public ProductController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetProducts()
    {
        List<GetProductsQueryResult> result = await _mediator.Send(new GetProductsQuery());
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetProduct(int id)
    {
        GetProductByIdQueryResult result = await _mediator.Send(new GetProductByIdQuery(id));
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> CreateProduct(CreateProductCommand command)
    {
        CreateProductCommandResult result = await _mediator.Send(command);
        return Ok(result);
    }

    [HttpPut]
    public async Task<IActionResult> UpdateProduct(UpdateProductCommand command)
    {
        UpdateProductCommandResult result = await _mediator.Send(command);
        return Ok(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteProduct(int id)
    {
        RemoveProductCommandResult result = await _mediator.Send(new RemoveProductCommand(id));
        return Ok(result);
    }
}

