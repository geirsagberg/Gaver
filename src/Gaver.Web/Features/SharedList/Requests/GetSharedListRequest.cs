using System.Text.Json.Serialization;
using Gaver.Web.Contracts;
using HybridModelBinding;
using Mediator;

namespace Gaver.Web.Features.SharedList.Requests;

public class GetSharedListRequest : IRequest<SharedListDto>, ISharedListRequest {
    [JsonIgnore] public int UserId { get; set; }

    [JsonIgnore]
    [HybridBindProperty(Source.Route)]
    public int WishListId { get; init; }
}
