using Flurl;
using Gaver.Common.Exceptions;
using Gaver.Common.Extensions;
using Gaver.Data;
using Gaver.Data.Entities;
using Gaver.Web.Contracts;
using Gaver.Web.Extensions;
using Gaver.Web.Features.Mail;
using Gaver.Web.Features.Utils;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace Gaver.Web.Features.MyList;

public class MyListHandler(GaverContext context, IClientNotifier clientNotifier, IMailSender mailSender, IHostUrlAccessor hostUrlAccessor, IAccessChecker accessChecker) : IRequestHandler<UpdateWishRequest>,
    IRequestHandler<GetMyListRequest, MyListDto>,
    IRequestHandler<SetWishesOrderRequest>,
    IRequestHandler<AddWishRequest, WishDto>,
    IRequestHandler<DeleteWishRequest, DeleteWishResponse>,
    IRequestHandler<ResetListRequest> {
    public async ValueTask<WishDto> Handle(AddWishRequest request, CancellationToken cancellationToken) {
        var wishList = context.WishLists.Single(wl => wl.UserId == request.UserId);
        var wish = new Wish {
            Title = request.Title,
            Url = request.Url,
            Created = DateTimeOffset.UtcNow,
            WishList = wishList
        };
        context.Add(wish);
        await context.SaveChangesAsync(cancellationToken);
        wishList.WishesOrder = wishList.WishesOrder.IsNullOrEmpty()
            ? await context.Wishes.Where(w => w.WishList == wishList).Select(w => w.Id)
                .ToArrayAsync(cancellationToken)
            : [.. wishList.WishesOrder, wish.Id];

        await context.SaveChangesAsync(cancellationToken);
        await clientNotifier.RefreshListAsync(wishList.Id);
        return MyListMappings.ToWishDto(wish);
    }

    public async ValueTask<DeleteWishResponse> Handle(DeleteWishRequest request, CancellationToken cancellationToken) {
        var wish = await context.Set<Wish>().Include(w => w.WishList).ThenInclude(wishList => wishList!.Wishes)
            .SingleAsync(w => w.Id == request.WishId, cancellationToken);

        var wishListId = await context.GetUserWishListId(request.UserId);

        context.Remove(wish);
        await context.SaveChangesAsync(cancellationToken);
        wish.WishList!.WishesOrder = wish.WishList.WishesOrder.IsNullOrEmpty()
            ? wish.WishList.Wishes.Select(w => w.Id).ToArray()
            : wish.WishList.WishesOrder.Except([request.WishId]).ToArray();
        await context.SaveChangesAsync(cancellationToken);
        await clientNotifier.RefreshListAsync(wishListId);
        return new DeleteWishResponse {
            WishesOrder = wish.WishList.WishesOrder
        };
    }

    public async ValueTask<MyListDto> Handle(GetMyListRequest request, CancellationToken cancellationToken = default) {
        var model = await context.Set<WishList>()
            .Where(wl => wl.UserId == request.UserId)
            .Select(MyListMappings.MyListDtoProjection)
            .SingleAsync(cancellationToken);

        if (model.WishesOrder.Length != model.Wishes.Count) {
            model.WishesOrder = model.Wishes.Select(w => w.Id).ToArray();
        }

        return model;
    }

    public async ValueTask<Unit> Handle(ResetListRequest request, CancellationToken cancellationToken) {
        var wishList = await GetUserWishListWithWishes(request, cancellationToken);
        var user = await context.Users.SingleAsync(u => u.Id == request.UserId, cancellationToken);
        wishList.Wishes = wishList.Wishes.Where(w => request.KeepWishes.Contains(w.Id)).ToHashSet();
        wishList.WishesOrder = wishList.WishesOrder.IsNullOrEmpty()
            ? wishList.Wishes.Select(w => w.Id).ToArray()
            : wishList.WishesOrder.Intersect(request.KeepWishes).ToArray();
        await context.SaveChangesAsync(cancellationToken);
        await clientNotifier.RefreshListAsync(wishList.Id);

        var mail = new MailModel {
            To = await GetEmailsOfUsersWithAccess(wishList.Id, cancellationToken),
            Content = $@"<h1>{user.Name} har oppdatert ønskelisten sin!</h1>
<p>Hvis du har tidligere krysset av for at du har kjøpt noe, må du krysse av på nytt :)</p>
<p><a href='{Url.Combine(hostUrlAccessor.GetHostUrl(), "list", wishList.Id.ToString())}'>Klikk her for å åpne listen.</a></p>
",
            Subject = $"{user.Name} har oppdatert ønskelisten sin!"
        };
        await mailSender.SendAsync(mail, cancellationToken);
        return Unit.Value;
    }

    public async ValueTask<Unit> Handle(SetWishesOrderRequest request, CancellationToken cancellationToken) {
        var wishList = await GetUserWishListWithWishes(request, cancellationToken);
        var wishIds = await context.Set<Wish>().Where(w => w.WishListId == wishList.Id).Select(w => w.Id)
            .ToListAsync(cancellationToken);
        if (wishIds.Intersect(request.WishesOrder).Count() != wishIds.Count) {
            throw new FriendlyException("Ugyldig rekkefølge");
        }

        wishList.WishesOrder = request.WishesOrder;
        await context.SaveChangesAsync(cancellationToken);
        await clientNotifier.RefreshListAsync(wishList.Id);
        return Unit.Value;
    }

    public async ValueTask<Unit> Handle(UpdateWishRequest request, CancellationToken cancellationToken) {
        var wish = await context.GetOrDieAsync<Wish>(request.WishId);

        if (request.Title != null) {
            wish.Title = request.Title;
        }

        if (request.Url != null) {
            wish.Url = request.Url;
        }

        await context.SaveChangesAsync(cancellationToken);
        await clientNotifier.RefreshListAsync(wish.WishListId);
        return Unit.Value;
    }

    private async Task<WishList> GetUserWishListWithWishes(IAuthenticatedRequest request, CancellationToken cancellationToken) =>
        await context.Set<WishList>()
            .Include(w => w.Wishes)
            .SingleAsync(wl => wl.UserId == request.UserId, cancellationToken);

    /// <summary>Friends and group members, who can all see the list.</summary>
    private async Task<List<string>> GetEmailsOfUsersWithAccess(int wishListId, CancellationToken cancellationToken) {
        var userIds = await accessChecker.GetUserIdsWithAccess(wishListId, cancellationToken);
        return await context.Users.Where(u => userIds.Contains(u.Id)).Select(u => u.Email).ToListAsync(cancellationToken);
    }
}
