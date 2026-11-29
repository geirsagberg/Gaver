using Gaver.Web.Features.Users;

namespace Gaver.Web.Features.Fakes;

public class FakeUserInfoClient : IUserInfoClient {
    public Task<UserInfo> GetUserInfoAsync(string accessToken, CancellationToken cancellationToken) =>
        Task.FromResult(new UserInfo {
            Name = accessToken,
            Nickname = accessToken,
            Email = accessToken.ToLowerInvariant().Replace(' ', '.') + "@example.invalid"
        });
}
