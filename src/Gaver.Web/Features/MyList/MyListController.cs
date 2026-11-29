using Gaver.Web.Features.Shared.Models;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace Gaver.Web.Features.MyList;

public class MyListController(IMediator mediator) : GaverControllerBase {
    [HttpGet]
    public ValueTask<MyListDto> GetMyList() => mediator.Send(new GetMyListRequest());

    [HttpPost]
    public ValueTask<WishDto> Post(AddWishRequest request) => mediator.Send(request);

    [HttpPost("Order")]
    public async Task SetWishesOrder(SetWishesOrderRequest request) => await mediator.Send(request);

    [HttpPost("Share")]
    public ValueTask<ShareListResponse> ShareList(ShareListRequest request) => mediator.Send(request);

    [HttpPatch("{wishId:int}")]
    public async Task UpdateWish(UpdateWishRequest request) => await mediator.Send(request);

    [HttpDelete("{wishId:int}")]
    public ValueTask<DeleteWishResponse> Delete(DeleteWishRequest request) => mediator.Send(request);

    [HttpPost("{wishId:int}/Option")]
    public ValueTask<WishOptionDto> AddWishOption(AddWishOptionRequest request) => mediator.Send(request);

    [HttpPost("Reset")]
    public async Task ResetList(ResetListRequest request) => await mediator.Send(request);
}
