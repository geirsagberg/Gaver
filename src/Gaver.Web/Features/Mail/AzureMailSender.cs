using Azure;
using Azure.Communication.Email;
using Azure.Identity;
using Gaver.Common.Attributes;
using Gaver.Web.Contracts;
using Gaver.Web.Options;

namespace Gaver.Web.Features.Mail;

/// <summary>Sends mail through Azure Communication Services, signed in as the app's managed identity, so it needs no secret.</summary>
[SingletonService]
public class AzureMailSender(MailOptions options) : IMailSender {
    private readonly EmailClient client = new(new Uri(options.Endpoint), new DefaultAzureCredential());

    public async Task SendAsync(MailModel mail, CancellationToken cancellationToken = default) {
        var message = new EmailMessage(
            options.NoReplyAddress,
            new EmailRecipients(mail.To.Select(to => new EmailAddress(to))),
            new EmailContent(mail.Subject ?? "") { Html = mail.Content });
        await client.SendAsync(WaitUntil.Started, message, cancellationToken);
    }
}
