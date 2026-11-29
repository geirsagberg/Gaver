using Gaver.Web.Features.SharedList.Requests;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace Gaver.Web.Features.SharedList;

public class SharedListsController(IMediator mediator) : GaverControllerBase {
    [HttpGet("{wishListId:int}")]
    public ValueTask<SharedListDto> Get(GetSharedListRequest request) => mediator.Send(request);

    [HttpPut("{wishListId:int}/{wishId:int}/Bought")]
    public ValueTask<SharedWishDto> SetBought(SetBoughtRequest request) => mediator.Send(request);

    [HttpGet("{wishListId:int}/Access")]
    public ValueTask<ListAccessStatus> CheckSharedListAccess(CheckSharedListAccessRequest request) => mediator.Send(
        request);
}
