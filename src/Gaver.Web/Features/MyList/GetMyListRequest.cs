using System.Text.Json.Serialization;
using Gaver.Web.Contracts;
using Mediator;

namespace Gaver.Web.Features.MyList;

public class GetMyListRequest : IRequest<MyListDto>, IAuthenticatedRequest {
    [JsonIgnore] public int UserId { get; set; }
}
