namespace Releases.Domain.Entities;

/// <summary>
/// A single STD test visit record for a partner.
/// Each visit is a separate row -- full history is preserved.
/// The DataBlob is an AES-256 encrypted JSON string.
/// </summary>
public sealed class UserPartnerSTDStatus
{
    public int Id { get; init; }
    public Guid StatusGuid { get; init; }
    public Guid PartnerGuid { get; init; }

    public DateTime CreatedDate { get; init; }
    public DateTime ModifiedDate { get; set; }

    // Encrypted JSON containing test date, verified flag, notes, and per-STD results.
    // See Releases.Shared/Models/STDStatusRecord.cs for the decrypted shape.
    public string DataBlob { get; init; } = string.Empty;
}
