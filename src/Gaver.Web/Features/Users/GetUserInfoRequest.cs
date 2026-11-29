using Gaver.Web.Contracts;
using Mediator;

namespace Gaver.Web.Features.Users;

public class GetUserInfoRequest : IRequest<CurrentUserDto>, IAuthenticatedRequest {
    public int UserId { get; set; }
}
