using System.Threading.Tasks;
using AwesomeAssertions;
using Gaver.Data.Entities;
using Gaver.TestUtils;
using Gaver.Web.Features.Auth;
using Xunit;

namespace Gaver.Web.Tests.Features.Auth;

public class AccessCheckerTests : DbTestBase<AccessChecker> {
    [Fact]
    public async Task Can_access_wishList_of_other_member_in_group() {
        var alice = new User {
            Name = "Alice",
            PrimaryIdentityId = "1"
        };
        var bob = new User {
            Name = "Bob",
            PrimaryIdentityId = "2"
        };
        Context.AddRange(new UserGroup {
            Name = "Familien",
            CreatedByUser = alice,
            Users = {
                alice,
                bob
            }
        });
        await Context.SaveChangesAsync();

        await TestSubject.CheckWishListAccess(bob.WishList!.Id, alice.Id);
    }

    [Fact]
    public async Task Users_with_access_are_friends_and_group_members_but_never_the_owner() {
        var alice = new User { Name = "Alice", PrimaryIdentityId = "alice" };
        var bob = new User { Name = "Bob", PrimaryIdentityId = "bob" };
        var carol = new User { Name = "Carol", PrimaryIdentityId = "carol" };
        var dave = new User { Name = "Dave", PrimaryIdentityId = "dave" };
        Context.AddRange(alice, bob, carol, dave);
        Context.Add(new UserGroup { Name = "Familien", CreatedByUser = alice, Users = { alice, carol } });
        await Context.SaveChangesAsync();
        Context.Add(new UserFriendConnection { UserId = bob.Id, FriendId = alice.Id });
        await Context.SaveChangesAsync();

        var userIds = await TestSubject.GetUserIdsWithAccess(alice.WishList!.Id);

        userIds.Should().BeEquivalentTo([bob.Id, carol.Id]);
    }
}
