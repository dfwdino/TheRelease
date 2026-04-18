using Releases.Shared.Models;
using Releases.Shared.Responses;

namespace Releases.Web.State;

/// <summary>
/// In-memory store for all decrypted user data.
/// Populated on login by loading and decrypting API responses.
/// Cleared on logout along with SessionStateService.
///
/// All lists are held decrypted here so components never need to
/// decrypt on every render -- decryption happens once on load.
///
/// Thread safety: Blazor WASM is single-threaded, so no locking needed.
/// </summary>
public sealed class AppState
{
    // Decrypted activity records, newest first.
    public List<ActivityRecord> Activities { get; private set; } = [];

    // Decrypted partner records, sorted by LastUsedDate desc.
    public List<PartnerRecord> Partners { get; private set; } = [];

    // Decrypted user profile (null if not yet saved).
    public UserProfileRecord? UserProfile { get; private set; }

    // Lookup values loaded from AppReleaseSettings -- never encrypted.
    public IReadOnlyList<LookupItemResponse> SexualOrientations { get; private set; } = [];
    public IReadOnlyList<LookupItemResponse> PartnerSexOptions  { get; private set; } = [];
    public IReadOnlyList<LookupItemResponse> Roles              { get; private set; } = [];
    public IReadOnlyList<LookupItemResponse> Positions          { get; private set; } = [];
    public IReadOnlyList<LookupItemResponse> ActivityTypes      { get; private set; } = [];
    public IReadOnlyList<LookupItemResponse> ProtectionTypes    { get; private set; } = [];
    public IReadOnlyList<LookupItemResponse> STDTypes           { get; private set; } = [];
    public IReadOnlyList<LookupItemResponse> TimesOfDay         { get; private set; } = [];
    public IReadOnlyList<LookupItemResponse> Climax             { get; private set; } = [];

    // True while the initial data load is running after login.
    public bool IsLoading { get; private set; }

    // Raised when any state changes -- components subscribe to re-render.
    public event Action? OnChange;

    // -------------------------------------------------------------------------
    // Load -- called once after login
    // -------------------------------------------------------------------------

    public void SetLoading(bool loading)
    {
        IsLoading = loading;
        NotifyChanged();
    }

    public void SetActivities(List<ActivityRecord> records)
    {
        Activities = records;
        NotifyChanged();
    }

    public void SetPartners(List<PartnerRecord> records)
    {
        Partners = records;
        NotifyChanged();
    }

    public void SetUserProfile(UserProfileRecord? profile)
    {
        UserProfile = profile;
        NotifyChanged();
    }

    public void SetLookups(
        IReadOnlyList<LookupItemResponse> orientations,
        IReadOnlyList<LookupItemResponse> sexOptions,
        IReadOnlyList<LookupItemResponse> roles,
        IReadOnlyList<LookupItemResponse> positions,
        IReadOnlyList<LookupItemResponse> activityTypes,
        IReadOnlyList<LookupItemResponse> protectionTypes,
        IReadOnlyList<LookupItemResponse> stdTypes,
        IReadOnlyList<LookupItemResponse> timesOfDay,
        IReadOnlyList<LookupItemResponse> climax)
    {
        SexualOrientations = [.. orientations.OrderBy(x => x.Name)];
        PartnerSexOptions  = [.. sexOptions.OrderBy(x => x.Name)];
        Roles              = [.. roles.OrderBy(x => x.Name)];
        Positions          = [.. positions.OrderBy(x => x.Name)];
        ActivityTypes      = [.. activityTypes.OrderBy(x => x.Name)];
        ProtectionTypes    = [.. protectionTypes.OrderBy(x => x.Name)];
        STDTypes           = [.. stdTypes.OrderBy(x => x.Name)];
        TimesOfDay         = [.. timesOfDay.OrderBy(x => x.Name)];
        Climax             = [.. climax.OrderBy(x => x.Name)];
        NotifyChanged();
    }

    // -------------------------------------------------------------------------
    // Mutation helpers -- keep lists in sync without a full reload
    // -------------------------------------------------------------------------

    public void AddActivity(ActivityRecord record)
    {
        Activities.Insert(0, record);  // newest first
        NotifyChanged();
    }

    public void UpdateActivity(ActivityRecord updated)
    {
        var i = Activities.FindIndex(a => a.ActivityGuid == updated.ActivityGuid);
        if (i >= 0) Activities[i] = updated;
        NotifyChanged();
    }

    public void RemoveActivity(Guid activityGuid)
    {
        Activities.RemoveAll(a => a.ActivityGuid == activityGuid);
        NotifyChanged();
    }

    public void AddPartner(PartnerRecord record)
    {
        Partners.Insert(0, record);
        NotifyChanged();
    }

    public void UpdatePartner(PartnerRecord updated)
    {
        var i = Partners.FindIndex(p => p.PartnerGuid == updated.PartnerGuid);
        if (i >= 0) Partners[i] = updated;
        NotifyChanged();
    }

    public void RemovePartner(Guid partnerGuid)
    {
        Partners.RemoveAll(p => p.PartnerGuid == partnerGuid);
        NotifyChanged();
    }

    // -------------------------------------------------------------------------
    // Clear -- called on logout
    // -------------------------------------------------------------------------

    public void Clear()
    {
        Activities     = [];
        Partners       = [];
        UserProfile    = null;
        IsLoading      = false;
        NotifyChanged();
    }

    private void NotifyChanged() => OnChange?.Invoke();
}
