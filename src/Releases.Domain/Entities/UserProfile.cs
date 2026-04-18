namespace Releases.Domain.Entities;

/// <summary>
/// Optional encrypted profile data for the user themselves.
/// Separate from the Users table so the auth record stays lean
/// and the profile blob stays zero-knowledge like all other user data.
/// One row per user -- created on first profile save, not at registration.
/// </summary>
public sealed class UserProfile
{
    public int Id { get; init; }
    public Guid ProfileGuid { get; init; }
    public Guid UserGuid { get; init; }

    public DateTime CreatedDate { get; init; }
    public DateTime ModifiedDate { get; set; }

    // Encrypted JSON containing the user's own sexual orientation and any personal notes.
    // See Releases.Shared/Models/UserProfileRecord.cs for the decrypted shape.
    public string DataBlob { get; init; } = string.Empty;
}
