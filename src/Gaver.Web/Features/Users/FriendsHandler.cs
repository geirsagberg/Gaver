using Gaver.Data;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace Gaver.Web.Features.Users;

public class FriendsHandler(GaverContext context) : IRequestHandler<GetFriendsRequest, List<FriendDto>> {
    public async ValueTask<List<FriendDto>> Handle(GetFriendsRequest request, CancellationToken cancellationToken) {
        var userId = request.UserId;
        // Sharing a group with someone makes them a friend too.
        return await context.Users
            .Where(u => u.Id != userId
                        && (context.UserFriendConnections.Any(c => c.UserId == userId && c.FriendId == u.Id)
                            || u.Groups.Any(g => g.Users.Any(member => member.Id == userId))))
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
