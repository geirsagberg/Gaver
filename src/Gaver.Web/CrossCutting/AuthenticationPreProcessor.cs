using System.Net;
using Gaver.Common.Exceptions;
using Gaver.Web.Contracts;
using Gaver.Web.Exceptions;
using Gaver.Web.MvcUtils;
using Mediator;

namespace Gaver.Web.CrossCutting;

public class AuthenticationPreProcessor<TMessage, TResponse>(IHttpContextAccessor httpContextAccessor) : MessagePreProcessor<TMessage, TResponse>
    where TMessage : IMessage, IAuthenticatedRequest {
    protected override ValueTask Handle(TMessage message, CancellationToken cancellationToken) {
        var user = httpContextAccessor.HttpContext?.User;
        if (user?.Identity?.IsAuthenticated != true) {
            throw new HttpException(HttpStatusCode.Unauthorized);
        }

        var userId = user.Claims.SingleOrDefault(c => c.Type == GaverClaimTypes.GaverUserId)?.Value;
        if (userId == null) {
            throw new FriendlyException("Ugyldig bruker");
        }

        message.UserId = int.Parse(userId);
        return default;
    }
}
