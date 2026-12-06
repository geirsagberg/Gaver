using System.Text.Json.Serialization;
using Gaver.Web.Contracts;
using HybridModelBinding;
using Mediator;

namespace Gaver.Web.Features.Chat;

public class MarkChatReadRequest : IRequest, ISharedListRequest {
    public int LastReadMessageId { get; init; }

    [JsonIgnore]
    [HybridBindProperty(Source.Route)]
    public int WishListId { get; set; }

    [JsonIgnore] public int UserId { get; set; }
}
