namespace Releases.Domain.Entities;

/// <summary>
/// A sexual partner associated with a user.
/// The DataBlob is an AES-256 encrypted JSON string.
/// LastUsedDate is stored unencrypted so the server can sort partners
/// by most recently used without decrypting anything.
/// </summary>
public sealed class UserPartner
{
    public int Id { get; init; }
    public Guid PartnerGuid { get; init; }
    public Guid UserGuid { get; init; }

    public DateTime CreatedDate { get; init; }
    public DateTime ModifiedDate { get; set; }

    // Updated each time the partner is referenced in a new or edited event.
    // Stored plaintext so the server can order partners without touching the blob.
    public DateTime LastUsedDate { get; set; }

    // Encrypted JSON containing nickname, age, sex, role preferences,
    // active status, likes, soft limits, hard limits, sexual orientation, and notes.
    // See Releases.Shared/Models/PartnerRecord.cs for the decrypted shape.
    public string DataBlob { get; init; } = string.Empty;
}
