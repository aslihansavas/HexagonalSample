using HexagonalSample.Application.CQRS.Handlers.CategoryHandlers;
using Microsoft.Extensions.DependencyInjection;

namespace HexagonalSample.Application.DependencyResolvers;

public static class UseCaseResolver
{
    public static IServiceCollection AddUseCaseService(this IServiceCollection services)
    {
        // MediatR - tüm handler'ları otomatik kaydet
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(CreateCategoryCommandHandler).Assembly));

        return services;
    }
}
