using System.Text.Json.Serialization;
using Gaver.Web.Contracts;
using Mediator;

namespace Gaver.Web.Features.MyList;

public class SetWishesOrderRequest : IRequest, IAuthenticatedRequest {
    public int[] WishesOrder { get; set; } = Array.Empty<int>();

    [JsonIgnore] public int UserId { get; set; }
}
