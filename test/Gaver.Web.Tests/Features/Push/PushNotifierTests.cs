using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AwesomeAssertions;
using Gaver.Data.Entities;
using Gaver.TestUtils;
using Gaver.Web.Contracts;
using Gaver.Web.Features.Chat;
using Gaver.Web.Features.Push;
using Gaver.Web.Options;
using LightInject;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using WebPush;
using Xunit;
using PushSubscription = Gaver.Data.Entities.PushSubscription;

namespace Gaver.Web.Tests.Features.Push;

public class PushNotifierTests : DbTestBase<PushNotifier> {
    private readonly User alice = new() { Name = "Alice", PrimaryIdentityId = "alice" };
    private readonly User bob = new() { Name = "Bob", PrimaryIdentityId = "bob" };
    private readonly User carol = new() { Name = "Carol", PrimaryIdentityId = "carol" };
    private readonly PushOptions options = new() { PublicKey = "public", PrivateKey = "private", Subject = "https://example.com" };

    public PushNotifierTests() {
        Container.RegisterInstance(options);
        Context.AddRange(alice, bob, carol);
        Context.SaveChanges();
        Context.AddRange(
            new PushSubscription { UserId = bob.Id, Endpoint = "https://push/bob", P256dh = "k", Auth = "a" },
            new PushSubscription { UserId = carol.Id, Endpoint = "https://push/carol", P256dh = "k", Auth = "a" });
        Context.SaveChanges();
    }

    private IWebPushClient Client => Get<IWebPushClient>();

    private Task Notify(params int[] userIds) => TestSubject.MessageAdded(new ChatMessageDto {
        Id = 1,
        WishListId = alice.WishList!.Id,
        Text = "Secret gift idea",
        User = new ChatUserDto { Id = carol.Id, Name = carol.Name }
    }, userIds);

    private List<(string Endpoint, string Payload)> Sent() => Client.ReceivedCalls()
        .Select(call => call.GetArguments())
        .Select(args => (((WebPush.PushSubscription)args[0]!).Endpoint, (string)args[1]!))
        .ToList();

    [Fact]
    public async Task Sends_who_wrote_and_where_but_not_the_text() {
        await Notify(bob.Id);

        var (endpoint, payload) = Sent().Should().ContainSingle().Subject;
        endpoint.Should().Be("https://push/bob");
        payload.Should().Contain("Alices liste").And.Contain("Carol skrev en melding")
            .And.Contain($"/list/{alice.WishList!.Id}/chat").And.NotContain("Secret");
    }

    [Fact]
    public async Task Skips_people_who_have_the_chat_on_screen() {
        Get<IChatReaders>().IsReading(bob.Id, alice.WishList!.Id).Returns(true);

        await Notify(bob.Id);

        Sent().Should().BeEmpty();
    }

    [Fact]
    public async Task Sends_nothing_when_push_is_off() {
        options.PrivateKey = "";

        await Notify(bob.Id);

        Sent().Should().BeEmpty();
    }

    [Fact]
    public async Task Removes_expired_subscriptions() {
        Client.SendNotificationAsync(Arg.Any<WebPush.PushSubscription>(), Arg.Any<string>(), Arg.Any<VapidDetails>(), Arg.Any<CancellationToken>())
            .ThrowsAsync(new WebPushException("Gone", new WebPush.PushSubscription(), new HttpResponseMessage(HttpStatusCode.Gone)));

        await Notify(bob.Id);

        Context.PushSubscriptions.Select(s => s.UserId).Should().Equal(carol.Id);
    }
}
