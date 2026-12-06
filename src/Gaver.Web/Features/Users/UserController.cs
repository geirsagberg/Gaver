using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace Gaver.Web.Features.Users;

public class UserController(IMediator mediator) : GaverControllerBase {
    [HttpGet]
    public ValueTask<CurrentUserDto> GetUserInfo() => mediator.Send(new GetUserInfoRequest());

    [HttpGet("/api/Friends")]
    public ValueTask<List<FriendDto>> GetFriends() => mediator.Send(new GetFriendsRequest());

    [HttpPost]
    public async Task UpdateUserInfo() => await mediator.Send(new UpdateUserInfoRequest());
}
