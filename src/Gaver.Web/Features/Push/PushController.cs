using Gaver.Web.Options;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace Gaver.Web.Features.Push;

public class PushController(IMediator mediator, PushOptions options) : GaverControllerBase {
    /// <summary>The key the browser needs to subscribe. Null when push is off.</summary>
    [HttpGet("Key")]
    public PushKeyDto GetKey() => new(options.IsEnabled ? options.PublicKey : null);

    [HttpPut("Subscription")]
    public async Task SaveSubscription(SaveSubscriptionRequest request) => await mediator.Send(request);

    [HttpDelete("Subscription")]
    public async Task DeleteSubscription(DeleteSubscriptionRequest request) => await mediator.Send(request);
}

public record PushKeyDto(string? PublicKey);
