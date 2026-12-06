namespace Gaver.Web.Contracts;

/// <summary>Who has a chat open on screen right now, so they get no push for it.</summary>
public interface IChatReaders {
    void Set(string connectionId, int userId, int? wishListId);
    bool IsReading(int userId, int wishListId);
}
