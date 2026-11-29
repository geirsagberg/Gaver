using Gaver.Web.Options;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Gaver.Web.Features.Auth;

public class AuthController(Auth0Settings auth0Settings, IConfiguration configuration) : GaverControllerBase {
    [HttpGet]
    [AllowAnonymous]
    public AuthSettingsDto GetAuthSettings()
        => new(auth0Settings.ClientId, auth0Settings.Domain, auth0Settings.Audience, configuration.UseFakes());
}

public record AuthSettingsDto(string ClientId, string Domain, string Audience, bool Fake);
