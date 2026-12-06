using System.Diagnostics;
using System.Threading.Tasks;
using AwesomeAssertions;
using Xunit;
using Xunit.Abstractions;

namespace Gaver.Web.Tests.Features.Version;

public class VersionTests(CustomWebApplicationFactory webAppFactory, ITestOutputHelper testOutputHelper) : WebTestBase(webAppFactory, testOutputHelper) {
    [Fact]
    public async Task Reports_the_commit_it_was_built_from() {
        var head = Process.Start(new ProcessStartInfo("git", "rev-parse HEAD") { RedirectStandardOutput = true })!;
        var expected = (await head.StandardOutput.ReadToEndAsync()).Trim();

        var version = await Client.GetStringAsync("/version");

        version.Should().Be(expected);
    }
}
