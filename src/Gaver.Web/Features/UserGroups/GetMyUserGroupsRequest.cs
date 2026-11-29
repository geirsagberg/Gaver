using Gaver.Web.Contracts;
using Mediator;

namespace Gaver.Web.Features.UserGroups;

public class GetMyUserGroupsRequest : IRequest<UserGroupsDto>, IAuthenticatedRequest {
    public int UserId { get; set; }
}
