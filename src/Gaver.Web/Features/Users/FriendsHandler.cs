using Gaver.Data;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace Gaver.Web.Features.Users;

public class FriendsHandler(GaverContext context) : IRequestHandler<GetFriendsRequest, List<FriendDto>> {
    public async ValueTask<List<FriendDto>> Handle(GetFriendsRequest request, CancellationToken cancellationToken) {
        var userId = request.UserId;
        return await context.UserFriendConnections.Where(c => c.UserId == userId).Select(c => c.Friend!)
            .Select(friend => new FriendDto {
                Id = friend.Id,
                WishListId = friend.WishList!.Id,
                Name = friend.Name,
                PictureUrl = friend.PictureUrl,
                UnreadCount = context.ChatMessages.Count(m =>
                    m.WishListId == friend.WishList!.Id
                    && m.UserId != userId
                    && m.Id > context.ChatReads
                        .Where(r => r.UserId == userId && r.WishListId == m.WishListId)
                        .Select(r => r.LastReadMessageId)
                        .FirstOrDefault())
            })
            .ToListAsync(cancellationToken);
    }
}
