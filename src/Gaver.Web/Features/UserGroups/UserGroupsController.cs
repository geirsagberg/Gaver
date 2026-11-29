using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace Gaver.Web.Features.UserGroups;

public class UserGroupsController(IMediator mediator) : GaverControllerBase {
    [HttpGet]
    public ValueTask<UserGroupsDto> GetMyUserGroups() => mediator.Send(new GetMyUserGroupsRequest());

    [HttpPost]
    public ValueTask<UserGroupDto> CreateUserGroup(CreateUserGroupRequest request) => mediator.Send(request);

    [HttpPatch("{userGroupId:int}")]
    public async Task UpdateUserGroup(UpdateUserGroupRequest request) => await mediator.Send(request);

    [HttpDelete("{userGroupId:int}")]
    public async Task DeleteUserGroup(DeleteUserGroupRequest request) => await mediator.Send(request);
}
