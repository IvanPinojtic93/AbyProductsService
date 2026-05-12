using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using ProductsService.Application.Common;
using ProductsService.Application.Common.Behaviors;
using ProductsService.Application.Common.CQRS;
using ProductsService.Application.Features.Products;
using ProductsService.Application.Features.Products.Commands.CreateProduct;
using ProductsService.Application.Features.Products.Commands.DeleteProduct;
using ProductsService.Application.Features.Products.Commands.MarkAvailable;
using ProductsService.Application.Features.Products.Commands.MarkUnavailable;
using ProductsService.Application.Features.Products.Commands.UpdateProduct;
using ProductsService.Application.Features.Products.Queries.GetProduct;
using ProductsService.Application.Features.Products.Queries.GetProducts;
using ProductsService.Application.Features.Products.Queries.GetTags;
using ProductsService.Application.Features.Tags.Commands.CreateTag;
using ProductsService.Application.Features.Tags.Commands.DeleteTag;
using ProductsService.Application.Features.Tags.Commands.UpdateTag;
using ProductsService.Application.Features.Tags.Queries.GetAllTags;
using ProductsService.Application.Features.Tags.Queries.GetTag;
using ProductsService.Domain.Entities;

namespace ProductsService.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Validators
        services.AddScoped<IValidator<CreateProductCommand>, CreateProductCommandValidator>();
        services.AddScoped<IValidator<UpdateProductCommand>, UpdateProductCommandValidator>();
        services.AddScoped<IValidator<CreateTagCommand>, CreateTagCommandValidator>();
        services.AddScoped<IValidator<UpdateTagCommand>, UpdateTagCommandValidator>();

        // Concrete handlers
        services.AddScoped<CreateProductCommandHandler>();
        services.AddScoped<UpdateProductCommandHandler>();
        services.AddScoped<CreateTagCommandHandler>();
        services.AddScoped<UpdateTagCommandHandler>();

        // Queries
        services.AddScoped<IQueryHandler<GetProductsQuery, Result<GetProductsResult>>, GetProductsQueryHandler>();
        services.AddScoped<IQueryHandler<GetProductQuery, Result<ProductDto>>, GetProductQueryHandler>();

        // Tags handler uses cache decorator
        services.AddScoped<IQueryHandler<GetTagsQuery, Result<string[]>>, CachedGetTagsQueryHandler>();

        // Decorated handlers (validation + inner handler)
        services.AddScoped<ICommandHandler<CreateProductCommand, Result<ProductDto>>>(sp =>
            new ValidatingCommandHandler<CreateProductCommand, Result<ProductDto>>(
                sp.GetRequiredService<CreateProductCommandHandler>(),
                sp.GetServices<IValidator<CreateProductCommand>>(),
                Result<ProductDto>.Fail));

        services.AddScoped<ICommandHandler<UpdateProductCommand, Result<ProductDto>>>(sp =>
            new ValidatingCommandHandler<UpdateProductCommand, Result<ProductDto>>(
                sp.GetRequiredService<UpdateProductCommandHandler>(),
                sp.GetServices<IValidator<UpdateProductCommand>>(),
                Result<ProductDto>.Fail));

        services.AddScoped<ICommandHandler<DeleteProductCommand, Result>>(sp =>
            sp.GetRequiredService<DeleteProductCommandHandler>());
        services.AddScoped<ICommandHandler<MarkUnavailableCommand, Result>>(sp =>
            sp.GetRequiredService<MarkUnavailableCommandHandler>());
        services.AddScoped<ICommandHandler<MarkAvailableCommand, Result>>(sp =>
            sp.GetRequiredService<MarkAvailableCommandHandler>());

        // Non-validated handlers (Delete/Mark just need a valid ID from the route)
        services.AddScoped<DeleteProductCommandHandler>();
        services.AddScoped<MarkUnavailableCommandHandler>();
        services.AddScoped<MarkAvailableCommandHandler>();

        // Tags
        services.AddScoped<IQueryHandler<GetAllTagsQuery, Result<IEnumerable<Tag>>>, GetAllTagsQueryHandler>();
        services.AddScoped<IQueryHandler<GetTagQuery, Result<Tag>>, GetTagQueryHandler>();

        services.AddScoped<ICommandHandler<CreateTagCommand, Result<Tag>>>(sp =>
            new ValidatingCommandHandler<CreateTagCommand, Result<Tag>>(
                sp.GetRequiredService<CreateTagCommandHandler>(),
                sp.GetServices<IValidator<CreateTagCommand>>(),
                Result<Tag>.Fail));

        services.AddScoped<ICommandHandler<UpdateTagCommand, Result<Tag>>>(sp =>
            new ValidatingCommandHandler<UpdateTagCommand, Result<Tag>>(
                sp.GetRequiredService<UpdateTagCommandHandler>(),
                sp.GetServices<IValidator<UpdateTagCommand>>(),
                Result<Tag>.Fail));

        services.AddScoped<DeleteTagCommandHandler>();
        services.AddScoped<ICommandHandler<DeleteTagCommand, Result>>(sp =>
            sp.GetRequiredService<DeleteTagCommandHandler>());

        return services;
    }
}
