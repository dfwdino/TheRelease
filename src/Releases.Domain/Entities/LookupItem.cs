namespace Releases.Domain.Entities;

/// <summary>
/// A single row from any system lookup table (SexualOrientations, Roles, Positions, etc.).
/// All lookup tables share this exact shape -- the TableName property tells you which
/// table the row came from when working with them generically in the admin area.
/// Lookup data is application-owned plaintext -- never encrypted.
/// </summary>
public sealed class LookupItem
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTime CreatedDate { get; init; }
    public DateTime ModifiedDate { get; set; }

    // Not a database column -- set at the application layer when loading lookup items
    // generically so the admin UI knows which table to save changes back to.
    public string TableName { get; init; } = string.Empty;
}
