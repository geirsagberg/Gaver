using Gaver.Data;
using Gaver.Data.Entities;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace Gaver.Web.Features.Chat;

public class GetMessagesHandler(GaverContext context) : IRequestHandler<GetMessagesRequest, ChatDto> {
    public async ValueTask<ChatDto> Handle(GetMessagesRequest message, CancellationToken token = default) {
        var messages = await context.Set<ChatMessage>()
            .Where(cm => cm.WishListId == message.WishListId)
            .OrderBy(cm => cm.Id)
            .Select(ChatMappings.ChatMessageProjection).ToListAsync(token);

        var lastReadMessageId = await context.ChatReads
            .Where(r => r.UserId == message.UserId && r.WishListId == message.WishListId)
            .Select(r => r.LastReadMessageId)
            .FirstOrDefaultAsync(token);

        return new ChatDto {
            Messages = messages,
            LastReadMessageId = lastReadMessageId
        };
    }
}
