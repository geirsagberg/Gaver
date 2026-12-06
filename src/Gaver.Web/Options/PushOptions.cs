using Gaver.Common.Extensions;

namespace Gaver.Web.Options;

/// <summary>VAPID keys for Web Push. Push is off when they are missing.</summary>
public class PushOptions {
    public string PublicKey { get; set; } = "";
    public string PrivateKey { get; set; } = "";
    public string Subject { get; set; } = "";

    public bool IsEnabled => PublicKey.IsNotEmpty() && PrivateKey.IsNotEmpty();
}
