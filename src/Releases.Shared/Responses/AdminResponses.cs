namespace Releases.Shared.Responses;

public sealed class AdminDashboardResponse
{
    public int TotalUsers { get; init; }
    public int ActiveLast7Days { get; init; }
    public int InactiveSince30Days { get; init; }
    public int InactiveSince60Days { get; init; }
}

/// <summary>
/// User record as seen by admin.
/// Contains only the non-encrypted columns from the Users table.
/// Admin can never see DataBlob contents -- zero knowledge is preserved.
/// </summary>
public sealed class AdminUserResponse
{
    public Guid UserGuid { get; init; }
    public string Email { get; init; } = string.Empty;
    public DateTime CreatedDate { get; init; }
    public DateTime LastActiveDate { get; init; }
    public bool IsLocked { get; init; }
    public DateTime? LockoutEndTime { get; init; }
}
