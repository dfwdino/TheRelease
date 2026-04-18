namespace Releases.Domain.Entities;

/// <summary>
/// A single logged sexual activity event owned by a user.
/// The DataBlob is an AES-256 encrypted JSON string.
/// The server stores and retrieves this blob without ever knowing its contents.
/// </summary>
public sealed class UserActivity
{
    public int Id { get; init; }
    public Guid ActivityGuid { get; init; }

    // Links back to the owning user. No FK constraint -- see database design notes.
    public Guid UserGuid { get; init; }

    public DateTime CreatedDate { get; init; }
    public DateTime ModifiedDate { get; set; }

    // Encrypted JSON containing event date, duration, partners, positions,
    // activity types, roles, protection used, and notes.
    // See Releases.Shared/Models/ActivityRecord.cs for the decrypted shape.
    public string DataBlob { get; init; } = string.Empty;
}
