using Gaver.Web.Contracts;
using Mediator;

namespace Gaver.Web.Features.Users;

public class GetFriendsRequest : IRequest<List<UserDto>>, IAuthenticatedRequest {
    public int UserId { get; set; }
}
