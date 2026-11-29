using Gaver.Web.Features.Users;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace Gaver.Web.Features.Invitations;

public class InvitationsController(IMediator mediator) : GaverControllerBase {
    [HttpGet("{token:guid}/Status")]
    public ValueTask<InvitationStatusDto> GetInvitationStatus(GetInvitationStatusRequest request) => mediator.Send(request);

    [HttpPost("{token:guid}/Accept")]
    public ValueTask<UserDto> AcceptInvitation(AcceptInvitationRequest request) => mediator.Send(request);
}
