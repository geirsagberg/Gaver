namespace Gaver.Web.Features.Users;

public class FriendDto {
    public int Id { get; set; }
    public int WishListId { get; set; }
    public string? Name { get; set; }
    public string? PictureUrl { get; set; }

    /// <summary>Chat messages on the friend's list that the current user hasn't read.</summary>
    public int UnreadCount { get; set; }
}
