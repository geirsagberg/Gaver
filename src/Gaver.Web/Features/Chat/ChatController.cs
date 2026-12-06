using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace Gaver.Web.Features.Chat;

public class ChatController(IMediator mediator) : GaverControllerBase {
    [HttpPost("{wishListId:int}")]
    public ValueTask<ChatMessageDto> AddMessage(AddMessageRequest request) => mediator.Send(request);

    [HttpGet("{wishListId:int}")]
    public ValueTask<ChatDto> GetMessages(GetMessagesRequest request) => mediator.Send(request);

    [HttpPost("{wishListId:int}/Read")]
    public async Task MarkRead(MarkChatReadRequest request) => await mediator.Send(request);
}
