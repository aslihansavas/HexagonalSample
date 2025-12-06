using MediatR;
using HexagonalSample.Application.CQRS.Results.CategoryResults;

namespace HexagonalSample.Application.CQRS.Queries.CategoryQueries;

public class GetCategoriesQuery : IRequest<List<GetCategoriesQueryResult>> { }

public class GetCategoryByIdQuery : IRequest<GetCategoryByIdQueryResult>
{
    public GetCategoryByIdQuery(int id) => Id = id;
    public int Id { get; set; }
}

