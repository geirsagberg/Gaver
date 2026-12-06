using System.Net;
using System.Text.Json;
using Gaver.Common.Attributes;
using Gaver.Data;
using Gaver.Web.Contracts;
using Gaver.Web.Features.Chat;
using Gaver.Web.Options;
using Microsoft.EntityFrameworkCore;
using WebPush;

namespace Gaver.Web.Features.Push;

[Service]
public class PushNotifier(GaverContext context, IWebPushClient client, PushOptions options, IChatReaders chatReaders, ILogger<PushNotifier> logger) : IPushNotifier {
    public async Task MessageAdded(ChatMessageDto chatMessage, IEnumerable<int> userIds) {
        if (!options.IsEnabled) return;

        var ids = userIds.Where(id => !chatReaders.IsReading(id, chatMessage.WishListId)).ToList();
        var subscriptions = await context.PushSubscriptions.Where(s => ids.Contains(s.UserId)).ToListAsync();
        if (subscriptions.Count == 0) return;

        var ownerName = await context.WishLists
            .Where(w => w.Id == chatMessage.WishListId)
            .Select(w => w.User!.Name)
            .SingleAsync();
        // Only who wrote and on which list, never the text, so gift talk stays off lock screens.
        var payload = JsonSerializer.Serialize(new PushMessage(
            $"{Possessive(ownerName)} liste",
            $"{chatMessage.User?.Name} skrev en melding",
            $"chat-{chatMessage.WishListId}",
            $"/list/{chatMessage.WishListId}/chat"), JsonSerializerOptions.Web);
        var vapid = new VapidDetails(options.Subject, options.PublicKey, options.PrivateKey);

        var expired = new List<Data.Entities.PushSubscription>();
        foreach (var subscription in subscriptions) {
            try {
                await client.SendNotificationAsync(
                    new PushSubscription(subscription.Endpoint, subscription.P256dh, subscription.Auth), payload, vapid);
            } catch (WebPushException exception) when (exception.StatusCode is HttpStatusCode.NotFound or HttpStatusCode.Gone) {
                expired.Add(subscription);
            } catch (Exception exception) {
                logger.LogWarning(exception, "Could not send push to subscription {SubscriptionId}", subscription.Id);
            }
        }

        if (expired.Count > 0) {
            context.RemoveRange(expired);
            await context.SaveChangesAsync();
        }
    }

    /// <summary>Norwegian possessive: "Alices", but "Hans'".</summary>
    private static string Possessive(string name) =>
        name.EndsWith('s') || name.EndsWith('x') || name.EndsWith('z') ? name + "'" : name + "s";

    private record PushMessage(string Title, string Body, string Tag, string Url);
}
