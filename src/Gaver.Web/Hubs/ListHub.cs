using Gaver.Common.Exceptions;
using Gaver.Data;
using Gaver.Web.Contracts;
using Gaver.Web.Extensions;
using Gaver.Web.Features.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace Gaver.Web.Hubs;

[Authorize]
public class ListHub(
    ILogger<ListHub> logger,
    GaverContext gaverContext,
    IAccessChecker accessChecker,
    IChatReaders chatReaders) : Hub<IListHubClient> {
    private static readonly HashSet<UserListConnection> UserListConnections = new();

    public static string[] GetConnectionIdsForUser(int userId)
        => UserListConnections.Where(ulc => ulc.UserId == userId).Select(ulc => ulc.ConnectionId).ToArray();

    public static string GetGroup(int listId) => $"List-{listId}";

    /// <summary>Every connection of a user, so they hear about chat messages on any list they can see.</summary>
    public static string GetUserGroup(int userId) => $"User-{userId}";

    public async Task<SubscriptionStatus> Subscribe(int listId) {
        var principal = Context.User ?? throw new FriendlyException("No user logged in");
        var userId = principal.GetUserId();
        await accessChecker.CheckWishListAccess(listId, userId);
        var connectionId = Context.ConnectionId;
        UserListConnections.Add(new UserListConnection {
            UserId = userId,
            ListId = listId,
            ConnectionId = connectionId
        });
        var group = GetGroup(listId);
        await Groups.AddToGroupAsync(connectionId, group);
        var status = GetStatus(listId);
        await Clients.Group(group).UpdateUsers(status);
        return status;
    }

    public override async Task OnConnectedAsync() {
        var userId = Context.User?.GetUserId() ?? throw new FriendlyException("No user logged in");
        await Groups.AddToGroupAsync(Context.ConnectionId, GetUserGroup(userId));
    }

    public async Task Unsubscribe(int listId) {
        UserListConnections.RemoveWhere(c => c.ConnectionId == Context.ConnectionId);
        var groupName = GetGroup(listId);
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, groupName);
        await Clients.Group(groupName).UpdateUsers(GetStatus(listId));
    }

    /// <summary>The chat this connection shows on screen, or null when none is visible.</summary>
    public async Task ReadChat(int? listId) {
        var userId = Context.User?.GetUserId() ?? throw new FriendlyException("No user logged in");
        if (listId is { } id) await accessChecker.CheckWishListAccess(id, userId);
        chatReaders.Set(Context.ConnectionId, userId, listId);
    }

    public Task UnsubscribeAll() {
        var listIds = UserListConnections
            .Where(c => c.ConnectionId == Context.ConnectionId)
            .Select(c => c.ListId).ToList();
        UserListConnections.RemoveWhere(c => c.ConnectionId == Context.ConnectionId);
        var tasks = listIds.Select(listId => {
            var status = GetStatus(listId);
            var groupName = GetGroup(listId);
            return Clients.Group(groupName).UpdateUsers(status);
        });
        return Task.WhenAll(tasks);
    }

    private SubscriptionStatus GetStatus(int listId) {
        var connections = UserListConnections.Where(c => c.ListId == listId).ToList();
        var userIds = connections.Select(c => c.UserId).ToList();
        var users = gaverContext.Users.Where(u => userIds.Contains(u.Id));
        var userModels = users.Select(UserMappings.UserDtoProjection).ToArray();
        return new SubscriptionStatus {
            CurrentUsers = userModels
        };
    }

    public override async Task OnDisconnectedAsync(Exception? ex) {
        logger.LogDebug("Connection {ConnectionId} disconnected", Context.ConnectionId);
        chatReaders.Set(Context.ConnectionId, 0, null);
        await UnsubscribeAll();
        await base.OnDisconnectedAsync(ex);
    }
}
