using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Mono.Share.OpenAPI.SchemeTransformer;
using Scalar.AspNetCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mono.Share.Methods
{
    public static class OpenAPI
    {
        public static void AddOpenApi(this IServiceCollection services)
        {
            OpenApiServiceCollectionExtensions.AddOpenApi(services, o =>
            {
                o.AddDocumentTransformer((document, context, cancellationToken) =>
                {
                    return Task.CompletedTask;
                });
                o.AddOperationTransformer((operation, context, cancellationToken) =>
                {
                    foreach (ProducesResponseTypeAttribute p in context.Description.ActionDescriptor.FilterDescriptors.Where(p => p.Filter is Microsoft.AspNetCore.Mvc.ProducesResponseTypeAttribute).Select(p => p.Filter))
                    {
                        if (!string.IsNullOrWhiteSpace(p.Description))
                            operation.Responses[p.StatusCode.ToString()].Description = p.Description;
                    }
                    return Task.CompletedTask;
                });
                o.AddSchemaTransformer((schema, context, cancellationToken) =>
                {
                    return Task.CompletedTask;
                });
                o.AddSchemaTransformer<EnumSchemaTransformer>();
                o.AddDocumentTransformer<BearerSecuritySchemeTransformer>();
                o.AddScalarTransformers();
            });
        }
        public static void MapOpenApi(this WebApplication app)
        {
            OpenApiEndpointRouteBuilderExtensions.MapOpenApi(app);
        }

    }
}
