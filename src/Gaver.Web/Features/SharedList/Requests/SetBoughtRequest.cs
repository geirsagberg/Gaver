using System.Text.Json.Serialization;
using Gaver.Web.Contracts;
using HybridModelBinding;
using Mediator;

namespace Gaver.Web.Features.SharedList.Requests;

public class SetBoughtRequest : IRequest<SharedWishDto>, ISharedListRequest {
    public bool IsBought { get; set; }

    [JsonIgnore]
    [HybridBindProperty(Source.Route)]
    public int WishId { get; set; }

    [JsonIgnore]
    [HybridBindProperty(Source.Route)]
    public int WishListId { get; set; }

    [JsonIgnore] public int UserId { get; set; }
}
