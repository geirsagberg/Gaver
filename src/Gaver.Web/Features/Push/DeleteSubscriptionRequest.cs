using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Gaver.Web.Contracts;
using Mediator;

namespace Gaver.Web.Features.Push;

public class DeleteSubscriptionRequest : IRequest, IAuthenticatedRequest {
    [Required]
    public string Endpoint { get; init; } = "";

    [JsonIgnore] public int UserId { get; set; }
}
