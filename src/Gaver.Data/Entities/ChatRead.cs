namespace Gaver.Data.Entities;

/// <summary>How far a user has read the chat on a wish list.</summary>
public class ChatRead {
    public int UserId { get; set; }
    public int WishListId { get; set; }
    public int LastReadMessageId { get; set; }

    public User? User { get; set; }
    public WishList? WishList { get; set; }
}
