using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Nodes;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace MiracleList_Backend.SwaggerExtensions;

/// <summary>
/// Für "x-enumNames" 
/// siehe https://github.com/RicoSuter/NJsonSchema/wiki/Enums
/// und
/// https://github.com/domaindrivendev/Swashbuckle.WebApi/issues/1287
/// </summary>
public class EnumSchemaFilter : ISchemaFilter
{
 public void Apply(IOpenApiSchema schema, SchemaFilterContext context)
 {
  if (context.Type.IsEnum && schema is OpenApiSchema concreteSchema)
  {
   var array = new JsonArray(Enum.GetNames(context.Type).Select(n => JsonValue.Create(n)).ToArray());
   concreteSchema.Extensions ??= new Dictionary<string, IOpenApiExtension>();
   concreteSchema.Extensions["x-enumNames"] = new JsonNodeExtension(array);
  }
 }
}