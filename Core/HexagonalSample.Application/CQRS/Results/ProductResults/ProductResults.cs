namespace HexagonalSample.Application.CQRS.Results.ProductResults;

public class CreateProductCommandResult : BaseCommandResult
{
    public int Id { get; set; }
}

public class UpdateProductCommandResult : BaseCommandResult { }

public class RemoveProductCommandResult : BaseCommandResult { }

public class GetProductsQueryResult
{
    public int Id { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
}

public class GetProductByIdQueryResult
{
    public int Id { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public int? CategoryId { get; set; }
}

