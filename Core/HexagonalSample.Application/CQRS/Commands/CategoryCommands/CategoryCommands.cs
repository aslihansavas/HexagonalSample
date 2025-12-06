using MediatR;
using HexagonalSample.Application.CQRS.Results.CategoryResults;

namespace HexagonalSample.Application.CQRS.Commands.CategoryCommands;

public class CreateCategoryCommand : IRequest<CreateCategoryCommandResult>
{
    public string CategoryName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}

public class UpdateCategoryCommand : IRequest<UpdateCategoryCommandResult>
{
    public int Id { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}

public class RemoveCategoryCommand : IRequest<RemoveCategoryCommandResult>
{
    public RemoveCategoryCommand(int id) => Id = id;
    public int Id { get; set; }
}

