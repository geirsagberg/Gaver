using Gaver.Common.Attributes;
using Gaver.Web.Contracts;
using Gaver.Web.Features.Chat;
using Gaver.Web.Hubs;
using Microsoft.AspNetCore.SignalR;

namespace Gaver.Web.Features.LiveUpdates;

[Service]
public class ClientNotifier(IHubContext<ListHub, IListHubClient> hub, IAccessChecker accessChecker) : IClientNotifier {
    public Task RefreshListAsync(int wishListId, int? excludeUserId = null) => hub.RefreshDataAsync(wishListId, excludeUserId);

    public async Task MessageAdded(int wishListId, ChatMessageDto chatMessage) {
        var userIds = await accessChecker.GetUserIdsWithAccess(wishListId);
        var recipients = userIds.Where(id => id != chatMessage.User?.Id).Select(ListHub.GetUserGroup).ToList();
        await hub.Clients.Groups(recipients).MessageAdded(chatMessage);
    }
}
