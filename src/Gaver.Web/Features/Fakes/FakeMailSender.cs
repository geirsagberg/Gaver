using Gaver.Common.Extensions;
using Gaver.Web.Contracts;
using Gaver.Web.Features.Mail;

namespace Gaver.Web.Features.Fakes;

public class FakeMailSender(ILogger<FakeMailSender> logger) : IMailSender {
    public Task SendAsync(MailModel mail, CancellationToken cancellationToken = default) {
        logger.LogInformation("Fake mail to {To}: {Subject}\n{Content}", mail.To.ToJoinedString(), mail.Subject, mail.Content);
        return Task.CompletedTask;
    }
}
