using MediatR;
using HexagonalSample.Application.CQRS.Queries.CategoryQueries;
using HexagonalSample.Application.CQRS.Results.CategoryResults;
using HexagonalSample.Domain.Entities;
using HexagonalSample.Domain.SecondaryPorts;

namespace HexagonalSample.Application.CQRS.Handlers.CategoryHandlers;

public class GetCategoriesQueryHandler : IRequestHandler<GetCategoriesQuery, List<GetCategoriesQueryResult>>
{
    private readonly ICategoryRepository _repository;

    public GetCategoriesQueryHandler(ICategoryRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<GetCategoriesQueryResult>> Handle(GetCategoriesQuery request, CancellationToken cancellationToken)
    {
        List<Category> categories = await _repository.GetAllAsync();
        return categories.Select(c => new GetCategoriesQueryResult
        {
            Id = c.Id,
            CategoryName = c.CategoryName,
            Description = c.Description
        }).ToList();
    }
}

public class GetCategoryByIdQueryHandler : IRequestHandler<GetCategoryByIdQuery, GetCategoryByIdQueryResult>
{
    private readonly ICategoryRepository _repository;

    public GetCategoryByIdQueryHandler(ICategoryRepository repository)
    {
        _repository = repository;
    }

    public async Task<GetCategoryByIdQueryResult> Handle(GetCategoryByIdQuery request, CancellationToken cancellationToken)
    {
        Category category = await _repository.GetByIdAsync(request.Id);
        return new GetCategoryByIdQueryResult
        {
            Id = category.Id,
            CategoryName = category.CategoryName,
            Description = category.Description
        };
    }
}

