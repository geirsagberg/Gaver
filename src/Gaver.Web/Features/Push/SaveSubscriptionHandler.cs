using System.Net;
using Gaver.Data;
using Gaver.Data.Entities;
using Gaver.Web.Exceptions;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace Gaver.Web.Features.Push;

public class SaveSubscriptionHandler(GaverContext context) : IRequestHandler<SaveSubscriptionRequest> {
    /// <summary>The browsers' push services. The server posts to the endpoint, so it must be one of these.</summary>
    private static readonly string[] PushServiceHosts = [
        "fcm.googleapis.com", "push.services.mozilla.com", "push.apple.com", "notify.windows.com"
    ];

    private static bool IsPushService(string endpoint) =>
        Uri.TryCreate(endpoint, UriKind.Absolute, out var uri) && uri.Scheme == Uri.UriSchemeHttps && uri.IsDefaultPort &&
        PushServiceHosts.Any(host => uri.Host == host || uri.Host.EndsWith("." + host));

    public async ValueTask<Unit> Handle(SaveSubscriptionRequest request, CancellationToken cancellationToken) {
        if (!IsPushService(request.Endpoint)) {
            throw new HttpException(HttpStatusCode.BadRequest, "Ukjent varseltjeneste");
        }

        // The endpoint identifies the browser, so a new login on the same browser takes it over.
        var subscription = await context.PushSubscriptions.SingleOrDefaultAsync(s => s.Endpoint == request.Endpoint, cancellationToken);
        if (subscription == null) {
            subscription = new PushSubscription { Endpoint = request.Endpoint };
            context.Add(subscription);
        }

        subscription.UserId = request.UserId;
        subscription.P256dh = request.Keys.P256dh;
        subscription.Auth = request.Keys.Auth;
        await context.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}
