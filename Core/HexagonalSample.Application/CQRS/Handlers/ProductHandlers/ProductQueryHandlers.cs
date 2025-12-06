using MediatR;
using HexagonalSample.Application.CQRS.Queries.ProductQueries;
using HexagonalSample.Application.CQRS.Results.ProductResults;
using HexagonalSample.Domain.Entities;
using HexagonalSample.Domain.SecondaryPorts;

namespace HexagonalSample.Application.CQRS.Handlers.ProductHandlers;

public class GetProductsQueryHandler : IRequestHandler<GetProductsQuery, List<GetProductsQueryResult>>
{
    private readonly IProductRepository _repository;

    public GetProductsQueryHandler(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<GetProductsQueryResult>> Handle(GetProductsQuery request, CancellationToken cancellationToken)
    {
        List<Product> products = await _repository.GetAllAsync();
        return products.Select(p => new GetProductsQueryResult
        {
            Id = p.Id,
            ProductName = p.ProductName,
            UnitPrice = p.UnitPrice
        }).ToList();
    }
}

public class GetProductByIdQueryHandler : IRequestHandler<GetProductByIdQuery, GetProductByIdQueryResult>
{
    private readonly IProductRepository _repository;

    public GetProductByIdQueryHandler(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<GetProductByIdQueryResult> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
    {
        Product product = await _repository.GetByIdAsync(request.Id);
        return new GetProductByIdQueryResult
        {
            Id = product.Id,
            ProductName = product.ProductName,
            UnitPrice = product.UnitPrice,
            CategoryId = product.CategoryId
        };
    }
}

