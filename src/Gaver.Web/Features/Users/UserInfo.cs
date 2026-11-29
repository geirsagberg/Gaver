namespace Gaver.Web.Features.Users;

public class UserInfo {
    public string? Email { get; set; }
    public string? Picture { get; set; }
    public string? Nickname { get; set; }
    public string? Name { get; set; }
}

public interface IUserInfoClient {
    Task<UserInfo> GetUserInfoAsync(string accessToken, CancellationToken cancellationToken);
}
