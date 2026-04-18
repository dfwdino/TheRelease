namespace Releases.Shared.Models;

/// <summary>
/// The decrypted contents of a UserPartner DataBlob.
/// This is the shape the Blazor client works with after decryption.
/// </summary>
public sealed class PartnerRecord
{
    // Guid of the UserPartner row -- used to identify which record to update/delete.
    public Guid PartnerGuid { get; set; }

    public string Nickname { get; set; } = string.Empty;
    public int? Age { get; set; }

    // Selected from the AppReleaseSettings.PartnerSex lookup table.
    // Managed by admin -- new options can be added without a code change.
    public string Sex { get; set; } = string.Empty;

    // Selected from the SexualOrientations lookup table.
    public string SexualOrientation { get; set; } = string.Empty;

    // Free text describing role preferences (top, bottom, switch, etc.).
    public string RolePreferences { get; set; } = string.Empty;

    // When false, the partner is hidden from new event selection but still appears
    // in reports and history. They can be reactivated at any time.
    public bool IsActive { get; set; } = true;

    // Free text fields -- NEVER shown in event details, only on the partner profile.
    public string Likes { get; set; } = string.Empty;
    public string SoftLimits { get; set; } = string.Empty;
    public string HardLimits { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;

    // Set by the client after loading from the unencrypted LastUsedDate column.
    public DateTime LastUsedDate { get; set; }
    public DateTime CreatedDate { get; set; }
}
