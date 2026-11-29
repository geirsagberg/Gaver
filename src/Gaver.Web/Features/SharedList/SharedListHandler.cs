using Gaver.Common.Exceptions;
using Gaver.Common.Extensions;
using Gaver.Data;
using Gaver.Data.Entities;
using Gaver.Data.Exceptions;
using Gaver.Web.Contracts;
using Gaver.Web.Features.SharedList.Requests;
using Gaver.Web.Features.Users;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace Gaver.Web.Features.SharedList;

public class SharedListHandler(GaverContext context, IClientNotifier clientNotifier, IAccessChecker accessChecker) :
    IRequestHandler<SetBoughtRequest, SharedWishDto>,
    IRequestHandler<GetSharedListRequest, SharedListDto>,
    IRequestHandler<CheckSharedListAccessRequest, ListAccessStatus> {
    public async ValueTask<ListAccessStatus> Handle(CheckSharedListAccessRequest request,
        CancellationToken cancellationToken = default) {
        var wishListOwnerId = await context.WishLists.Where(wl => wl.Id == request.WishListId)
            .Select(wl => wl.UserId)
            .SingleOrDefaultAsync(cancellationToken);
        if (wishListOwnerId == 0) {
            throw new EntityNotFoundException<WishList>(request.WishListId);
        }

        if (wishListOwnerId == request.UserId) {
            return ListAccessStatus.Owner;
        }

        if (await accessChecker.HasWishListAccess(request.WishListId, request.UserId, cancellationToken)) {
            return ListAccessStatus.Invited;
        }

        return ListAccessStatus.NotInvited;
    }

    public async ValueTask<SharedListDto> Handle(GetSharedListRequest message,
        CancellationToken cancellationToken = default) {
        var results = await context.Set<WishList>()
            .Where(wl => wl.Id == message.WishListId)
            .Select(SharedListMappings.SharedListDtoProjection)
            .ToListAsync(cancellationToken);

        var model = results.SingleOrThrow(new FriendlyException("Listen finnes ikke"));

        var owner = await context.Set<User>()
            .Where(u => u.WishList!.Id == message.WishListId)
            .Select(UserMappings.UserDtoProjection)
            .SingleAsync(cancellationToken);

        // var canSeeMyList = await context.Set<Invitation>()
        //     .AnyAsync(i => i.WishList!.UserId == message.UserId && i.UserId == owner.Id, cancellationToken);

        model.CanSeeMyList = true;

        model.Users.Add(owner);
        return model;
    }

    public async ValueTask<SharedWishDto> Handle(SetBoughtRequest message, CancellationToken cancellationToken) {
        var wish = GetWish(message.WishId, message.WishListId);
        var userId = message.UserId;
        if (wish.BoughtByUserId != null && wish.BoughtByUserId != userId) {
            throw new FriendlyException("Wish has already been bought by someone else");
        }

        if (message.IsBought) {
            wish.BoughtByUserId = userId;
        } else {
            wish.BoughtByUserId = null;
        }

        await context.SaveChangesAsync(cancellationToken);

        await clientNotifier.RefreshListAsync(message.WishListId, userId);
        return SharedListMappings.ToSharedWishDto(wish);
    }

    private Wish GetWish(int wishId, int wishListId) {
        var wish = context.GetOrDie<Wish>(wishId);
        if (wish.WishListId != wishListId) {
            throw new FriendlyException($"Wish {wishId} does not belong to list {wishListId}");
        }

        return wish;
    }
}
