using System.ComponentModel.DataAnnotations;
using Gaver.Data.Contracts;

namespace Gaver.Data.Entities;

/// <summary>A browser or device where a user has turned on push notifications.</summary>
public class PushSubscription : IEntityWithId {
    public int Id { get; set; }
    public int UserId { get; set; }

    [MaxLength(2048)]
    [Required]
    public string Endpoint { get; set; } = "";

    [MaxLength(200)]
    [Required]
    public string P256dh { get; set; } = "";

    [MaxLength(200)]
    [Required]
    public string Auth { get; set; } = "";

    public User? User { get; set; }
}
