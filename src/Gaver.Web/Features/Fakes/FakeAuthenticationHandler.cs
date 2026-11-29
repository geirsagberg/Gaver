using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

namespace Gaver.Web.Features.Fakes;

/// <summary>
/// Signs in whoever the access token names. The token is just a display name, such as "Alice".
/// </summary>
public class FakeAuthenticationHandler(
    IOptionsMonitor<AuthenticationSchemeOptions> options,
    ILoggerFactory logger,
    UrlEncoder encoder) : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder) {
    public const string SchemeName = "Fake";

    protected override Task<AuthenticateResult> HandleAuthenticateAsync() {
        var name = GetAccessToken();
        if (string.IsNullOrWhiteSpace(name)) {
            return Task.FromResult(AuthenticateResult.NoResult());
        }

        Context.Items["access_token"] = name;
        var identity = new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier, "fake|" + name.ToLowerInvariant())], SchemeName);
        var ticket = new AuthenticationTicket(new ClaimsPrincipal(identity), SchemeName);
        return Task.FromResult(AuthenticateResult.Success(ticket));
    }

    private string? GetAccessToken() {
        var header = Request.Headers.Authorization.ToString();
        if (header.StartsWith("Bearer ", StringComparison.Ordinal)) {
            return header["Bearer ".Length..];
        }

        // SignalR sends the token in the query string.
        return Request.Path.StartsWithSegments("/hub") ? Request.Query["access_token"].FirstOrDefault() : null;
    }
}
