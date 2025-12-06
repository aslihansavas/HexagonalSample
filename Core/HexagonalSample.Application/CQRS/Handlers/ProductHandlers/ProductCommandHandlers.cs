using MediatR;
using HexagonalSample.Application.CQRS.Commands.ProductCommands;
using HexagonalSample.Application.CQRS.Results.ProductResults;
using HexagonalSample.Domain.Entities;
using HexagonalSample.Domain.SecondaryPorts;

namespace HexagonalSample.Application.CQRS.Handlers.ProductHandlers;

public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, CreateProductCommandResult>
{
    private readonly IProductRepository _repository;

    public CreateProductCommandHandler(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<CreateProductCommandResult> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        Product product = new()
        {
            ProductName = request.ProductName,
            UnitPrice = request.UnitPrice,
            CategoryId = request.CategoryId,
            CreatedDate = DateTime.Now
        };
        await _repository.CreateAsync(product);
        return new CreateProductCommandResult
        {
            Id = product.Id,
            IsSuccess = true,
            Message = "Ürün oluşturuldu."
        };
    }
}

public class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommand, UpdateProductCommandResult>
{
    private readonly IProductRepository _repository;

    public UpdateProductCommandHandler(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<UpdateProductCommandResult> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
    {
        Product product = await _repository.GetByIdAsync(request.Id);
        product.ProductName = request.ProductName;
        product.UnitPrice = request.UnitPrice;
        product.CategoryId = request.CategoryId;
        product.UpdatedDate = DateTime.Now;
        await _repository.SaveChangesAsync();
        return new UpdateProductCommandResult
        {
            IsSuccess = true,
            Message = "Ürün güncellendi."
        };
    }
}

public class RemoveProductCommandHandler : IRequestHandler<RemoveProductCommand, RemoveProductCommandResult>
{
    private readonly IProductRepository _repository;

    public RemoveProductCommandHandler(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<RemoveProductCommandResult> Handle(RemoveProductCommand request, CancellationToken cancellationToken)
    {
        Product product = await _repository.GetByIdAsync(request.Id);
        await _repository.DeleteAsync(product);
        return new RemoveProductCommandResult
        {
            IsSuccess = true,
            Message = "Ürün silindi."
        };
    }
}

