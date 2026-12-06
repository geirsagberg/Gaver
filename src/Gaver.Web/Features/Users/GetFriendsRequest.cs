using Gaver.Web.Contracts;
using Mediator;

namespace Gaver.Web.Features.Users;

public class GetFriendsRequest : IRequest<List<FriendDto>>, IAuthenticatedRequest {
    public int UserId { get; set; }
}
