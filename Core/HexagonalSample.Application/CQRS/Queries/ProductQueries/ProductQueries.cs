using MediatR;
using HexagonalSample.Application.CQRS.Results.ProductResults;

namespace HexagonalSample.Application.CQRS.Queries.ProductQueries;

public class GetProductsQuery : IRequest<List<GetProductsQueryResult>> { }

public class GetProductByIdQuery : IRequest<GetProductByIdQueryResult>
{
    public GetProductByIdQuery(int id) => Id = id;
    public int Id { get; set; }
}

