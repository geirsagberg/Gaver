using System.Linq;
using System.Threading.Tasks;
using AwesomeAssertions;
using Gaver.Data.Entities;
using Gaver.TestUtils;
using Gaver.Web.Exceptions;
using Gaver.Web.Features.Push;
using Xunit;

namespace Gaver.Web.Tests.Features.Push;

public class SubscriptionTests : DbTestBase {
    private readonly User alice = new() { Name = "Alice", PrimaryIdentityId = "alice" };
    private readonly User bob = new() { Name = "Bob", PrimaryIdentityId = "bob" };

    public SubscriptionTests() {
        Context.AddRange(alice, bob);
        Context.SaveChanges();
    }

    private Task Save(User user, string endpoint) => new SaveSubscriptionHandler(Context).Handle(new SaveSubscriptionRequest {
        UserId = user.Id,
        Endpoint = endpoint,
        Keys = new SubscriptionKeys { P256dh = "key", Auth = "auth" }
    }, default).AsTask();

    private Task Delete(User user, string endpoint) => new DeleteSubscriptionHandler(Context).Handle(new DeleteSubscriptionRequest {
        UserId = user.Id,
        Endpoint = endpoint
    }, default).AsTask();

    private (int UserId, string Endpoint)[] Subscriptions() => Context.PushSubscriptions
        .OrderBy(s => s.Id).AsEnumerable().Select(s => (s.UserId, s.Endpoint)).ToArray();

    [Fact]
    public async Task Keeps_one_subscription_per_device() {
        await Save(alice, "https://fcm.googleapis.com/fcm/send/phone");
        await Save(alice, "https://fcm.googleapis.com/fcm/send/laptop");
        await Save(alice, "https://fcm.googleapis.com/fcm/send/phone");

        Subscriptions().Should().Equal((alice.Id, "https://fcm.googleapis.com/fcm/send/phone"), (alice.Id, "https://fcm.googleapis.com/fcm/send/laptop"));
    }

    [Fact]
    public async Task New_login_on_the_same_browser_takes_over_the_subscription() {
        await Save(alice, "https://fcm.googleapis.com/fcm/send/shared");
        await Save(bob, "https://fcm.googleapis.com/fcm/send/shared");

        Subscriptions().Should().Equal((bob.Id, "https://fcm.googleapis.com/fcm/send/shared"));
    }

    [Theory]
    [InlineData("https://intranet.local/hook")]
    [InlineData("http://fcm.googleapis.com/fcm/send/x")]
    [InlineData("https://fcm.googleapis.com.evil.example/x")]
    public async Task Rejects_endpoints_that_are_not_push_services(string endpoint) {
        var save = () => Save(alice, endpoint);

        await save.Should().ThrowAsync<HttpException>();
        Subscriptions().Should().BeEmpty();
    }

    [Fact]
    public async Task Can_only_delete_own_subscription() {
        await Save(alice, "https://fcm.googleapis.com/fcm/send/phone");

        await Delete(bob, "https://fcm.googleapis.com/fcm/send/phone");
        Subscriptions().Should().HaveCount(1);

        await Delete(alice, "https://fcm.googleapis.com/fcm/send/phone");
        Subscriptions().Should().BeEmpty();
    }
}
