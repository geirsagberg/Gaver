using Gaver.Data;
using Gaver.Data.Entities;
using Gaver.Web.Features.Shared.Models;
using Mediator;

namespace Gaver.Web.Features.MyList;

public class WishOptionHandler(GaverContext context) : IRequestHandler<AddWishOptionRequest, WishOptionDto> {
    public async ValueTask<WishOptionDto> Handle(AddWishOptionRequest request, CancellationToken cancellationToken) {
        var wishOption = new WishOption {
            Title = request.Title,
            Url = request.Url,
            WishId = request.WishId
        };
        context.WishOptions.Add(wishOption);
        await context.SaveChangesAsync(cancellationToken);
        return WishOptionMappings.ToDto(wishOption);
    }
}
