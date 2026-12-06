using System.Collections.Concurrent;
using Gaver.Common.Attributes;
using Gaver.Web.Contracts;

namespace Gaver.Web.Hubs;

[SingletonService]
public class ChatReaders : IChatReaders {
    private readonly ConcurrentDictionary<string, (int UserId, int WishListId)> readers = new();

    public void Set(string connectionId, int userId, int? wishListId) {
        if (wishListId is { } id) {
            readers[connectionId] = (userId, id);
        } else {
            readers.TryRemove(connectionId, out _);
        }
    }

    public bool IsReading(int userId, int wishListId) => readers.Values.Contains((userId, wishListId));
}
