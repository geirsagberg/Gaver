using Gaver.Web.Contracts;
using Mediator;

namespace Gaver.Web.CrossCutting;

public class SharedListRequestPreProcessor<TMessage, TResponse>(IAccessChecker accessChecker) : MessagePreProcessor<TMessage, TResponse>
    where TMessage : IMessage, ISharedListRequest {
    protected override async ValueTask Handle(TMessage message, CancellationToken cancellationToken) {
        await accessChecker.CheckWishListAccess(message.WishListId, message.UserId, cancellationToken);
        await accessChecker.CheckNotOwner(message.WishListId, message.UserId, cancellationToken);
    }
}
