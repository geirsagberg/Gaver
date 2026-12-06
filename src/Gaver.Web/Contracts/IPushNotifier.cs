using Gaver.Web.Features.Chat;

namespace Gaver.Web.Contracts;

public interface IPushNotifier {
    Task MessageAdded(ChatMessageDto chatMessage, IEnumerable<int> userIds);
}
