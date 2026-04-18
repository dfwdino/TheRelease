using System.Text.Json;
using Releases.Shared.Models;
using Releases.Web.State;

namespace Releases.Web.Services;

/// <summary>
/// Loads and decrypts all user data from the API into AppState immediately after login.
/// Runs all API calls in parallel where possible to minimise load time.
/// </summary>
public sealed class DataLoaderService(
    ApiClientService api,
    IClientEncryptionService crypto,
    SessionStateService session,
    AppState appState)
{
    private static readonly JsonSerializerOptions JsonOpts =
        new() { PropertyNameCaseInsensitive = true };

    public async Task LoadAllAsync()
    {
        appState.SetLoading(true);

        // Lookups and user data can load in parallel -- neither depends on the other.
        var lookupsTask    = LoadLookupsAsync();
        var activitiesTask = LoadActivitiesAsync();
        var partnersTask   = LoadPartnersAsync();
        var profileTask    = LoadProfileAsync();

        await Task.WhenAll(lookupsTask, activitiesTask, partnersTask, profileTask);

        appState.SetLoading(false);
    }

    private async Task LoadLookupsAsync()
    {
        // All lookup tables loaded in parallel.
        var t1 = api.GetLookupAsync("SexualOrientations");
        var t2 = api.GetLookupAsync("PartnerSex");
        var t3 = api.GetLookupAsync("Roles");
        var t4 = api.GetLookupAsync("Positions");
        var t5 = api.GetLookupAsync("ActivityTypes");
        var t6 = api.GetLookupAsync("ProtectionTypes");
        var t7 = api.GetLookupAsync("STDTypes");
        var t8 = api.GetLookupAsync("TimesOfDay");
        var t9 = api.GetLookupAsync("Climax");

        await Task.WhenAll(t1, t2, t3, t4, t5, t6, t7, t8, t9);

        appState.SetLookups(
            t1.Result ?? [],
            t2.Result ?? [],
            t3.Result ?? [],
            t4.Result ?? [],
            t5.Result ?? [],
            t6.Result ?? [],
            t7.Result ?? [],
            t8.Result ?? [],
            t9.Result ?? []);
    }

    private async Task LoadActivitiesAsync()
    {
        var responses = await api.GetRecentActivitiesAsync();
        if (responses is null) return;

        var records = new List<ActivityRecord>();
        foreach (var r in responses)
        {
            try
            {
                var json   = crypto.Decrypt(r.DataBlob, session.Key2);
                var record = JsonSerializer.Deserialize<ActivityRecord>(json, JsonOpts);
                if (record is null) continue;

                // Timestamps are stored outside the blob -- copy them in.
                record.ActivityGuid  = r.ActivityGuid;
                record.CreatedDate   = r.CreatedDate;
                record.ModifiedDate  = r.ModifiedDate;
                records.Add(record);
            }
            catch
            {
                // Skip any blob that fails to decrypt -- don't crash the whole load.
                // This could happen if data was encrypted with a different key (shouldn't
                // occur in normal use but protects against corrupt data).
            }
        }

        appState.SetActivities(records);
    }

    private async Task LoadPartnersAsync()
    {
        var responses = await api.GetPartnersAsync();
        if (responses is null) return;

        var records = new List<PartnerRecord>();
        foreach (var r in responses)
        {
            try
            {
                var json   = crypto.Decrypt(r.DataBlob, session.Key2);
                var record = JsonSerializer.Deserialize<PartnerRecord>(json, JsonOpts);
                if (record is null) continue;

                record.PartnerGuid   = r.PartnerGuid;
                record.LastUsedDate  = r.LastUsedDate;
                record.CreatedDate   = r.CreatedDate;
                records.Add(record);
            }
            catch { /* skip corrupt blobs */ }
        }

        appState.SetPartners(records);
    }

    private async Task LoadProfileAsync()
    {
        var response = await api.GetProfileAsync();
        if (response is null)
        {
            // 204 No Content = no profile yet. Not an error.
            appState.SetUserProfile(null);
            return;
        }

        try
        {
            var json    = crypto.Decrypt(response.DataBlob, session.Key2);
            var profile = JsonSerializer.Deserialize<UserProfileRecord>(json, JsonOpts);
            appState.SetUserProfile(profile);
        }
        catch { appState.SetUserProfile(null); }
    }
}
