using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Gaver.Web.Contracts;
using Mediator;

namespace Gaver.Web.Features.Push;

/// <summary>The browser's push subscription, in the shape of <c>PushSubscription.toJSON()</c>.</summary>
public class SaveSubscriptionRequest : IRequest, IAuthenticatedRequest {
    [Required]
    [MaxLength(2048)]
    public string Endpoint { get; init; } = "";

    [Required]
    public SubscriptionKeys Keys { get; init; } = new();

    [JsonIgnore] public int UserId { get; set; }
}

public class SubscriptionKeys {
    [Required]
    [MaxLength(200)]
    public string P256dh { get; init; } = "";

    [Required]
    [MaxLength(200)]
    public string Auth { get; init; } = "";
}
