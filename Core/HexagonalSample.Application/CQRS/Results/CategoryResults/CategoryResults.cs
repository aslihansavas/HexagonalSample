namespace HexagonalSample.Application.CQRS.Results.CategoryResults;

public class CreateCategoryCommandResult : BaseCommandResult
{
    public int Id { get; set; }
}

public class UpdateCategoryCommandResult : BaseCommandResult { }

public class RemoveCategoryCommandResult : BaseCommandResult { }

public class GetCategoriesQueryResult
{
    public int Id { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}

public class GetCategoryByIdQueryResult
{
    public int Id { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}

