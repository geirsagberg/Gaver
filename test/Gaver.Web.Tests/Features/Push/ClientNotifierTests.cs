using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gaver.TestUtils;
using Gaver.Web.Contracts;
using Gaver.Web.Features.Chat;
using Gaver.Web.Features.LiveUpdates;
using NSubstitute;
using Xunit;

namespace Gaver.Web.Tests.Features.Push;

public class ClientNotifierTests : TestBase<ClientNotifier> {
    [Fact]
    public async Task Pushes_to_everyone_with_access_except_the_author() {
        Get<IAccessChecker>().GetUserIdsWithAccess(1).Returns([2, 3]);

        await TestSubject.MessageAdded(1, new ChatMessageDto { WishListId = 1, User = new ChatUserDto { Id = 3 } });

        await Get<IPushNotifier>().Received().MessageAdded(Arg.Any<ChatMessageDto>(),
            Arg.Is<IEnumerable<int>>(ids => ids.SequenceEqual(new[] { 2 })));
    }
}
