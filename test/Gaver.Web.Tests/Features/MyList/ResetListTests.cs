using System.Threading;
using System.Threading.Tasks;
using Gaver.Data.Entities;
using Gaver.TestUtils;
using Gaver.Web.Contracts;
using Gaver.Web.Features.Auth;
using Gaver.Web.Features.Mail;
using Gaver.Web.Features.MyList;
using LightInject;
using NSubstitute;
using Xunit;

namespace Gaver.Web.Tests.Features.MyList;

public class ResetListTests : DbTestBase<MyListHandler> {
    [Fact]
    public async Task Tells_friends_and_group_members() {
        var alice = new User { Name = "Alice", PrimaryIdentityId = "alice", Email = "alice@example.com" };
        var bob = new User { Name = "Bob", PrimaryIdentityId = "bob", Email = "bob@example.com" };
        var dave = new User { Name = "Dave", PrimaryIdentityId = "dave", Email = "dave@example.com" };
        Context.AddRange(alice, bob, dave);
        Context.SaveChanges();
        Context.Add(new UserFriendConnection { UserId = bob.Id, FriendId = alice.Id });
        Context.Add(new UserGroup { Name = "Familien", CreatedByUserId = alice.Id, Users = { alice, dave } });
        Context.SaveChanges();
        Container.Register<IAccessChecker, AccessChecker>();

        await TestSubject.Handle(new ResetListRequest { UserId = alice.Id }, default);

        await Get<IMailSender>().Received().SendAsync(
            Arg.Is<MailModel>(m => m.To.Count == 2 && m.To.Contains("bob@example.com") && m.To.Contains("dave@example.com")
                && m.Content.Contains($"list/{alice.WishList!.Id}'")),
            Arg.Any<CancellationToken>());
    }
}
