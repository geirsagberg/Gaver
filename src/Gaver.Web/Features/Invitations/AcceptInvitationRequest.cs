using System.Text.Json.Serialization;
using Gaver.Web.Contracts;
using Gaver.Web.Features.Users;
using HybridModelBinding;
using Mediator;

namespace Gaver.Web.Features.Invitations;

public class AcceptInvitationRequest : IRequest<UserDto>, IAuthenticatedRequest {
    [JsonIgnore]
    [HybridBindProperty(Source.Route)]
    public Guid Token { get; init; }

    [JsonIgnore] public int UserId { get; set; }
}
