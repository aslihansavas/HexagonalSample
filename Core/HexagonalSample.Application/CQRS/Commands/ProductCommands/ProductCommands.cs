using MediatR;
using HexagonalSample.Application.CQRS.Results.ProductResults;

namespace HexagonalSample.Application.CQRS.Commands.ProductCommands;

public class CreateProductCommand : IRequest<CreateProductCommandResult>
{
    public string ProductName { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public int? CategoryId { get; set; }
}

public class UpdateProductCommand : IRequest<UpdateProductCommandResult>
{
    public int Id { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public int? CategoryId { get; set; }
}

public class RemoveProductCommand : IRequest<RemoveProductCommandResult>
{
    public RemoveProductCommand(int id) => Id = id;
    public int Id { get; set; }
}

