using System.Reflection;
using Gaver.Common.Extensions;
using Gaver.Web.Exceptions;
using Gaver.Web.Extensions;
using Gaver.Web.Hubs;
using Gaver.Web.Options;
using HealthChecks.UI.Client;
using Hellang.Middleware.ProblemDetails;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;

namespace Gaver.Web;

public static class AppConfig {
    // The SDK appends the commit to the informational version: "1.3.0+<sha>".
    private static readonly string? Commit = typeof(AppConfig).Assembly
        .GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion
        .Split('+').ElementAtOrDefault(1);

    // Vite puts content-hashed bundles under /assets, so they never change and
    // can be cached forever. Everything else, index.html above all, must be
    // revalidated so clients pick up new bundle names after a deploy.
    private static void SetupStaticFiles(this WebApplication app) {
        var staticFileOptions = new StaticFileOptions {
            OnPrepareResponse = ctx =>
                ctx.Context.Response.Headers.CacheControl = IsAsset(ctx.Context.Request)
                    ? "public, max-age=31536000, immutable"
                    : "no-cache"
        };
        app.UseDefaultFiles();
        app.UseStaticFiles(staticFileOptions);

        // A missing bundle means the client runs a stale index.html. Clear its
        // cache so the next launch loads the current one.
        app.MapWhen(ctx => IsAsset(ctx.Request), assets => assets.Run(ctx => {
            ctx.Response.StatusCode = StatusCodes.Status404NotFound;
            ctx.Response.Headers["Clear-Site-Data"] = "\"cache\"";
            return Task.CompletedTask;
        }));
    }

    private static bool IsAsset(HttpRequest request) => request.Path.StartsWithSegments("/assets");

    public static void SetupPipeline(this WebApplication app) {
        if (app.Environment.IsProduction()) {
            app.UseHttpsRedirection();
#if !DEBUG
        app.UseHsts();
#endif
        }

        app.SetupStaticFiles();
        app.UseRouting();

        app.UseWhen(IsJsonRequest, app2 => app2.UseProblemDetails());

        app.UseHttpException();
        app.UseAuthentication();
        app.UseAuthorization();

        app.UseSwagger();
        app.UseSwaggerUI(c => {
            var auth0Settings = app.Services.GetRequiredService<Auth0Settings>();
            c.SwaggerEndpoint("/swagger/v1/swagger.json", "My API V1");
            c.OAuthClientId(auth0Settings.ClientId);
            c.OAuthAdditionalQueryStringParams(new Dictionary<string, string> {
                { "audience", auth0Settings.Audience }
            });
        });


        if (!app.Environment.IsTest()) {
            app.MapHealthChecks("/health", new HealthCheckOptions {
                ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
            });
        }

        // The commit this build came from. CI checks it before it swaps slots.
        app.MapGet("/version", () => Commit);

        app.MapHub<ListHub>("/hub");
        app.MapControllers();
        app.MapControllerRoute("API 404", "api/{*anything}", new {
            controller = "Error",
            action = "NotFound"
        });

        app.UseSpa(_ => { });
    }

    private static bool IsJsonRequest(HttpContext context) {
        var requestHeaders = context.Request.GetTypedHeaders();
        return requestHeaders.Accept.EmptyIfNull().Any(h => h.MediaType == "application/json") ||
               requestHeaders.ContentType?.MediaType == "application/json";
    }
}
