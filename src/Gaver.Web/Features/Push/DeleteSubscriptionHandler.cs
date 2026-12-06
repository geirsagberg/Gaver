using Gaver.Data;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace Gaver.Web.Features.Push;

public class DeleteSubscriptionHandler(GaverContext context) : IRequestHandler<DeleteSubscriptionRequest> {
    public async ValueTask<Unit> Handle(DeleteSubscriptionRequest request, CancellationToken cancellationToken) {
        await context.PushSubscriptions
            .Where(s => s.Endpoint == request.Endpoint && s.UserId == request.UserId)
            .ExecuteDeleteAsync(cancellationToken);
        return Unit.Value;
    }
}
