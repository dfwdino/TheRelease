namespace Releases.Shared.Models;

/// <summary>
/// The decrypted contents of a UserProfile DataBlob.
/// Stores personal profile information about the user themselves.
/// Encrypted and zero-knowledge like all other user data.
/// </summary>
public sealed class UserProfileRecord
{
    // Selected from the SexualOrientations lookup table.
    public string SexualOrientation { get; set; } = string.Empty;

    // General personal notes -- freeform.
    public string Notes { get; set; } = string.Empty;
}
