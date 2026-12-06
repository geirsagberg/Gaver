namespace Gaver.Web.Features.Chat;

public class ChatDto {
    public IList<ChatMessageDto> Messages { get; set; } = new List<ChatMessageDto>();

    /// <summary>The newest message the current user has read, or 0 if none.</summary>
    public int LastReadMessageId { get; set; }
}
