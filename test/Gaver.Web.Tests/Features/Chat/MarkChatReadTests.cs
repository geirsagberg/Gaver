using System.Linq;
using System.Threading.Tasks;
using AwesomeAssertions;
using Gaver.Data.Entities;
using Gaver.TestUtils;
using Gaver.Web.Features.Chat;
using Xunit;

namespace Gaver.Web.Tests.Features.Chat;

public class MarkChatReadTests : DbTestBase<MarkChatReadHandler> {
    private readonly User alice = new() { Name = "Alice", PrimaryIdentityId = "alice" };
    private readonly User bob = new() { Name = "Bob", PrimaryIdentityId = "bob" };

    public MarkChatReadTests() {
        Context.AddRange(alice, bob);
        Context.SaveChanges();
    }

    private int? LastRead() => Context.ChatReads
        .Where(r => r.UserId == bob.Id && r.WishListId == alice.WishList!.Id)
        .Select(r => (int?)r.LastReadMessageId)
        .SingleOrDefault();

    private Task MarkRead(int lastReadMessageId) => TestSubject.Handle(new MarkChatReadRequest {
        UserId = bob.Id,
        WishListId = alice.WishList!.Id,
        LastReadMessageId = lastReadMessageId
    }, default).AsTask();

    [Fact]
    public async Task Stores_read_position() {
        await MarkRead(5);

        LastRead().Should().Be(5);
    }

    [Fact]
    public async Task Read_position_only_moves_forward() {
        await MarkRead(5);
        await MarkRead(3);

        LastRead().Should().Be(5);
    }
}
