using Gaver.Web.Contracts;
using Mediator;

namespace Gaver.Web.CrossCutting;

public class MyWishRequestPreProcessor<TMessage, TResponse>(IAccessChecker accessChecker) : MessagePreProcessor<TMessage, TResponse>
    where TMessage : IMessage, IMyWishRequest {
    protected override async ValueTask Handle(TMessage message, CancellationToken cancellationToken) =>
        await accessChecker.CheckWishOwner(message.WishId, message.UserId, cancellationToken);
}
