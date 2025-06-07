using Micro.Methods.Class;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Scalar.AspNetCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Micro.Methods
{
    public static class Documenting
    {
        public static void AddDocumenting(this IServiceCollection services)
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
        public static void MapDocumenting(this WebApplication app)
        {
            OpenApiEndpointRouteBuilderExtensions.MapOpenApi(app);
            app.MapScalarApiReference(p =>
            {
                p.DefaultHttpClient = new(ScalarTarget.Node, ScalarClient.Fetch);
                p.DarkMode = true;
                p.Theme = ScalarTheme.BluePlanet;
            });
        }
    }
}
