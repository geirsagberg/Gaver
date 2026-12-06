using Gaver.Common.Attributes;
using Gaver.Web.Contracts;
using Gaver.Web.Features.Chat;
using Gaver.Web.Hubs;
using Microsoft.AspNetCore.SignalR;

namespace Gaver.Web.Features.LiveUpdates;

[Service]
public class ClientNotifier(IHubContext<ListHub, IListHubClient> hub, IAccessChecker accessChecker, IPushNotifier pushNotifier) : IClientNotifier {
    public Task RefreshListAsync(int wishListId, int? excludeUserId = null) => hub.RefreshDataAsync(wishListId, excludeUserId);

    public async Task MessageAdded(int wishListId, ChatMessageDto chatMessage) {
        var userIds = await accessChecker.GetUserIdsWithAccess(wishListId);
        var recipients = userIds.Where(id => id != chatMessage.User?.Id).ToList();
        await hub.Clients.Groups(recipients.Select(ListHub.GetUserGroup).ToList()).MessageAdded(chatMessage);
        await pushNotifier.MessageAdded(chatMessage, recipients);
    }
}
