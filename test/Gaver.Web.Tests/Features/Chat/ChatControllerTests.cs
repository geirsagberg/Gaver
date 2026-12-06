using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using AwesomeAssertions;
using Gaver.Data.Entities;
using Gaver.Web.Features.Chat;
using Xunit;
using Xunit.Abstractions;

namespace Gaver.Web.Tests.Features.Chat;

public class ChatControllerTests(CustomWebApplicationFactory webAppFactory, ITestOutputHelper testOutputHelper) : WebTestBase(webAppFactory, testOutputHelper) {
    private async Task<HttpResponseMessage> PostMessage(int length) {
        var alice = new User { Name = "Alice", PrimaryIdentityId = "alice" };
        var bob = new User { Name = "Bob", PrimaryIdentityId = "bob" };
        GaverContext.AddRange(alice, bob);
        GaverContext.SaveChanges();
        GaverContext.Add(new UserFriendConnection { UserId = bob.Id, FriendId = alice.Id });
        GaverContext.SaveChanges();
        SetAuthenticatedUser(bob);

        return await Client.PostAsJsonAsync($"/api/Chat/{alice.WishList!.Id}", new AddMessageRequest { Text = new string('a', length) });
    }

    [Fact]
    public async Task Accepts_messages_up_to_500_characters() {
        var response = await PostMessage(500);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Rejects_messages_over_500_characters() {
        var response = await PostMessage(501);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
}
