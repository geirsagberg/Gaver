using Flurl.Http;
using Gaver.Common.Attributes;
using Gaver.Web.Options;

namespace Gaver.Web.Features.Users;

[Service]
public class Auth0UserInfoClient(Auth0Settings auth0Settings) : IUserInfoClient {
    public Task<UserInfo> GetUserInfoAsync(string accessToken, CancellationToken cancellationToken) =>
        $"https://{auth0Settings.Domain}/userinfo"
            .WithOAuthBearerToken(accessToken)
            .GetJsonAsync<UserInfo>(cancellationToken: cancellationToken);
}
