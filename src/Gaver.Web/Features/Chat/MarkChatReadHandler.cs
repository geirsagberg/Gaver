using Gaver.Data;
using Gaver.Data.Entities;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace Gaver.Web.Features.Chat;

public class MarkChatReadHandler(GaverContext context) : IRequestHandler<MarkChatReadRequest> {
    public async ValueTask<Unit> Handle(MarkChatReadRequest request, CancellationToken cancellationToken) {
        var chatRead = await context.ChatReads.SingleOrDefaultAsync(
            r => r.UserId == request.UserId && r.WishListId == request.WishListId, cancellationToken);
        if (chatRead == null) {
            context.Add(new ChatRead {
                UserId = request.UserId,
                WishListId = request.WishListId,
                LastReadMessageId = request.LastReadMessageId
            });
        } else {
            // Read position only moves forward, so a slow request from another device can't undo it.
            chatRead.LastReadMessageId = Math.Max(chatRead.LastReadMessageId, request.LastReadMessageId);
        }

        await context.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}
