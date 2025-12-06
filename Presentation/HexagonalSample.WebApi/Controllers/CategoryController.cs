using MediatR;
using Microsoft.AspNetCore.Mvc;
using HexagonalSample.Application.CQRS.Commands.CategoryCommands;
using HexagonalSample.Application.CQRS.Queries.CategoryQueries;
using HexagonalSample.Application.CQRS.Results.CategoryResults;

namespace HexagonalSample.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoryController : ControllerBase
{
    private readonly IMediator _mediator;

    public CategoryController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetCategories()
    {
        List<GetCategoriesQueryResult> result = await _mediator.Send(new GetCategoriesQuery());
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetCategory(int id)
    {
        GetCategoryByIdQueryResult result = await _mediator.Send(new GetCategoryByIdQuery(id));
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> CreateCategory(CreateCategoryCommand command)
    {
        CreateCategoryCommandResult result = await _mediator.Send(command);
        return Ok(result);
    }

    [HttpPut]
    public async Task<IActionResult> UpdateCategory(UpdateCategoryCommand command)
    {
        UpdateCategoryCommandResult result = await _mediator.Send(command);
        return Ok(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCategory(int id)
    {
        RemoveCategoryCommandResult result = await _mediator.Send(new RemoveCategoryCommand(id));
        return Ok(result);
    }
}
