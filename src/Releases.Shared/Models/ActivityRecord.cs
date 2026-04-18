namespace Releases.Shared.Models;

/// <summary>
/// The decrypted contents of a UserActivity DataBlob.
/// This is the shape the Blazor client works with after decryption.
/// The server never sees this -- it only ever stores and returns the encrypted DataBlob.
/// </summary>
public sealed class ActivityRecord
{
    // Guid of the UserActivity row -- used to identify which record to update/delete.
    public Guid ActivityGuid { get; set; }

    // When the activity took place (not when it was logged).
    public DateOnly EventDate { get; set; }

    // Duration in minutes.
    public int Duration { get; set; }

    // Name from the TimesOfDay lookup table.
    public string TimeOfDay { get; set; } = string.Empty;

    public bool IsSolo { get; set; }

    // PartnerGuids of partners involved. Empty when IsSolo is true.
    public List<Guid> PartnerGuids { get; set; } = [];

    // Names from the Positions lookup table.
    public List<string> Positions { get; set; } = [];

    // Names from the ActivityTypes lookup table.
    public List<string> ActivityTypes { get; set; } = [];

    // Names from the Roles lookup table.
    public List<string> Roles { get; set; } = [];

    // Names from the ProtectionTypes lookup table.
    public List<string> ProtectionUsed { get; set; } = [];

    // Names from the Climax lookup table.
    public List<string> Climax { get; set; } = [];

    // Free text -- event-level notes only. Partner notes are never shown here.
    public string Notes { get; set; } = string.Empty;

    // Set by the client after loading -- not stored in the blob.
    // Used to sort activities newest first without parsing EventDate repeatedly.
    public DateTime CreatedDate { get; set; }
    public DateTime ModifiedDate { get; set; }
}
