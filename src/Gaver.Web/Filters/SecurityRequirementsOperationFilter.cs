using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Gaver.Web.Filters;

public class SecurityRequirementsOperationFilter : IOperationFilter {
    private static readonly List<string> scopes = ["openid profile email"];

    public void Apply(OpenApiOperation operation, OperationFilterContext context) {
        var filterPipeline = context.ApiDescription.ActionDescriptor.FilterDescriptors;
        var requireAuthorization = filterPipeline.Select(filterInfo => filterInfo.Filter)
            .Any(filter => filter is AuthorizeFilter);
        var allowAnonymous = filterPipeline.Select(filterInfo => filterInfo.Filter)
            .Any(filter => filter is IAllowAnonymousFilter);

        if (!requireAuthorization || allowAnonymous) {
            return;
        }

        operation.Responses ??= [];
        operation.Security ??= [];

        operation.Responses.Add("401", new OpenApiResponse { Description = "Unauthorized" });
        operation.Responses.Add("403", new OpenApiResponse { Description = "Forbidden" });

        operation.Security.Add(new OpenApiSecurityRequirement {
            [new OpenApiSecuritySchemeReference("oauth2", context.Document)] = scopes
        });
    }
}
