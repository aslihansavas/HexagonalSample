using MediatR;
using HexagonalSample.Application.CQRS.Commands.CategoryCommands;
using HexagonalSample.Application.CQRS.Results.CategoryResults;
using HexagonalSample.Domain.Entities;
using HexagonalSample.Domain.SecondaryPorts;

namespace HexagonalSample.Application.CQRS.Handlers.CategoryHandlers;

public class CreateCategoryCommandHandler : IRequestHandler<CreateCategoryCommand, CreateCategoryCommandResult>
{
    private readonly ICategoryRepository _repository;

    public CreateCategoryCommandHandler(ICategoryRepository repository)
    {
        _repository = repository;
    }

    public async Task<CreateCategoryCommandResult> Handle(CreateCategoryCommand request, CancellationToken cancellationToken)
    {
        Category category = new()
        {
            CategoryName = request.CategoryName,
            Description = request.Description,
            CreatedDate = DateTime.Now
        };
        await _repository.CreateAsync(category);
        return new CreateCategoryCommandResult
        {
            Id = category.Id,
            IsSuccess = true,
            Message = "Kategori oluşturuldu."
        };
    }
}

public class UpdateCategoryCommandHandler : IRequestHandler<UpdateCategoryCommand, UpdateCategoryCommandResult>
{
    private readonly ICategoryRepository _repository;

    public UpdateCategoryCommandHandler(ICategoryRepository repository)
    {
        _repository = repository;
    }

    public async Task<UpdateCategoryCommandResult> Handle(UpdateCategoryCommand request, CancellationToken cancellationToken)
    {
        Category category = await _repository.GetByIdAsync(request.Id);
        category.CategoryName = request.CategoryName;
        category.Description = request.Description;
        category.UpdatedDate = DateTime.Now;
        await _repository.SaveChangesAsync();
        return new UpdateCategoryCommandResult
        {
            IsSuccess = true,
            Message = "Kategori güncellendi."
        };
    }
}

public class RemoveCategoryCommandHandler : IRequestHandler<RemoveCategoryCommand, RemoveCategoryCommandResult>
{
    private readonly ICategoryRepository _repository;

    public RemoveCategoryCommandHandler(ICategoryRepository repository)
    {
        _repository = repository;
    }

    public async Task<RemoveCategoryCommandResult> Handle(RemoveCategoryCommand request, CancellationToken cancellationToken)
    {
        Category category = await _repository.GetByIdAsync(request.Id);
        await _repository.DeleteAsync(category);
        return new RemoveCategoryCommandResult
        {
            IsSuccess = true,
            Message = "Kategori silindi."
        };
    }
}

