using Gaver.Web.Contracts;
using Mediator;

namespace Gaver.Web.Features.Users;

public class UpdateUserInfoRequest : IRequest, IAuthenticatedRequest {
    public int UserId { get; set; }
}
