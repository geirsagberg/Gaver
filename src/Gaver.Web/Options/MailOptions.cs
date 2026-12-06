namespace Gaver.Web.Options;

public class MailOptions {
    /// <summary>The Azure Communication Services resource that sends mail, such as https://gaver.europe.communication.azure.com.</summary>
    public string Endpoint { get; set; } = "";
    public string FeedbackAddress { get; set; } = "";
    public string NoReplyAddress { get; set; } = "noreply@sagberg.net";
}
