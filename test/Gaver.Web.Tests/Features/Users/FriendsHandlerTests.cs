using System.Linq;
using System.Threading.Tasks;
using AwesomeAssertions;
using Gaver.Data.Entities;
using Gaver.TestUtils;
using Gaver.Web.Features.Users;
using Xunit;

namespace Gaver.Web.Tests.Features.Users;

public class FriendsHandlerTests : DbTestBase<FriendsHandler> {
    private readonly User alice = new() { Name = "Alice", PrimaryIdentityId = "alice" };
    private readonly User bob = new() { Name = "Bob", PrimaryIdentityId = "bob" };
    private readonly User carol = new() { Name = "Carol", PrimaryIdentityId = "carol" };

    public FriendsHandlerTests() {
        Context.AddRange(alice, bob, carol);
        Context.SaveChanges();
        Context.AddRange(
            new UserFriendConnection { UserId = bob.Id, FriendId = alice.Id },
            new UserFriendConnection { UserId = alice.Id, FriendId = bob.Id });
        Context.SaveChanges();
    }

    private ChatMessage Say(User user, string text) {
        var message = new ChatMessage { UserId = user.Id, WishListId = alice.WishList!.Id, Text = text };
        Context.Add(message);
        Context.SaveChanges();
        return message;
    }

    private async Task<int> UnreadCountForBob() {
        var friends = await TestSubject.Handle(new GetFriendsRequest { UserId = bob.Id }, default);
        return friends.Single(f => f.Id == alice.Id).UnreadCount;
    }

    [Fact]
    public async Task Counts_messages_from_others() {
        Say(carol, "Hei");
        Say(carol, "Noen der?");

        (await UnreadCountForBob()).Should().Be(2);
    }

    [Fact]
    public async Task Own_messages_are_not_unread() {
        Say(bob, "Jeg tar skjerfet");

        (await UnreadCountForBob()).Should().Be(0);
    }

    [Fact]
    public async Task Messages_up_to_the_read_position_are_not_unread() {
        var read = Say(carol, "Hei");
        Say(carol, "Noen der?");
        Context.Add(new ChatRead { UserId = bob.Id, WishListId = alice.WishList!.Id, LastReadMessageId = read.Id });
        Context.SaveChanges();

        (await UnreadCountForBob()).Should().Be(1);
    }

    [Fact]
    public async Task Group_members_count_as_friends() {
        var dave = new User { Name = "Dave", PrimaryIdentityId = "dave" };
        Context.Add(dave);
        Context.Add(new UserGroup { Name = "Familien", CreatedByUserId = bob.Id, Users = { bob, alice, dave } });
        Context.SaveChanges();

        var friends = await TestSubject.Handle(new GetFriendsRequest { UserId = bob.Id }, default);

        friends.Select(f => f.Name).Should().BeEquivalentTo("Alice", "Dave");
    }
}
