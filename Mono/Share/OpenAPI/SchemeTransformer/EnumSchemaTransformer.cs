using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
using System.Text;

namespace Mono.Share.OpenAPI.SchemeTransformer
{
    public sealed class EnumSchemaTransformer : IOpenApiSchemaTransformer
    {
        public Task TransformAsync(OpenApiSchema schema, OpenApiSchemaTransformerContext context, CancellationToken cancellationToken)
        {
            if(context?.JsonPropertyInfo?.PropertyType.Name == "InstituteGetMe") 
            { }
            if (context?.JsonPropertyInfo?.PropertyType.IsEnum == true)
            {
                var enumType = context.JsonPropertyInfo.PropertyType;
                var enumValues = Enum.GetValues(enumType).Cast<object>();
                var enumDesc = enumValues.Select(value =>
                {
                    var field = enumType.GetField(value.ToString()??"");

                    return new
                    {
                        Value = (int)value,
                        field?.Name,
                        field?.GetCustomAttribute<DescriptionAttribute>()?.Description
                    };
                });

                var openApiValueArray = new OpenApiArray();
                var openApiNameArray = new OpenApiArray();
                var openApiDescArray = new OpenApiArray();
                foreach (var item in enumDesc)
                {
                    openApiValueArray.Add(new OpenApiInteger(item.Value));
                    openApiNameArray.Add(new OpenApiString(item.Name));
                    openApiDescArray.Add(new OpenApiString(item.Description ?? item.Name));
                }
                schema.Extensions.Add("x-enum-varnames", openApiNameArray);
                schema.Extensions.Add("x-enum-descriptions", openApiDescArray);
                schema.Extensions.Add("enum", openApiNameArray);

                return Task.CompletedTask;
            }

            return Task.CompletedTask;
        }
    }
}
