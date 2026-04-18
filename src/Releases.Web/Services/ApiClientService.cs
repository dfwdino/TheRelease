using System.Net.Http.Json;
using Releases.Shared.Requests;
using Releases.Shared.Responses;

namespace Releases.Web.Services;

/// <summary>
/// Typed wrapper around HttpClient for all Releases API calls.
/// Automatically attaches the JWT Bearer token from SessionStateService
/// and resets the idle timer on every successful call.
/// Returns null on failure rather than throwing -- callers check for null
/// and read LastError for a user-facing message.
/// </summary>
public sealed class ApiClientService(
    HttpClient http,
    SessionStateService session)
{
    public string LastError { get; private set; } = string.Empty;

    // -------------------------------------------------------------------------
    // Auth
    // -------------------------------------------------------------------------

    public async Task<SaltResponse?> GetSaltAsync(string email)
        => await GetAsync<SaltResponse>($"api/auth/salt?email={Uri.EscapeDataString(email)}", requiresAuth: false);

    public async Task<LoginResponse?> LoginAsync(LoginRequest request)
        => await PostAsync<LoginRequest, LoginResponse>("api/auth/login", request, requiresAuth: false);

    public async Task<LoginResponse?> RegisterAsync(RegisterRequest request)
        => await PostAsync<RegisterRequest, LoginResponse>("api/auth/register", request, requiresAuth: false);

    public async Task<LoginResponse?> AdminLoginAsync(AdminLoginRequest request)
        => await PostAsync<AdminLoginRequest, LoginResponse>("api/admin/login", request, requiresAuth: false);

    // -------------------------------------------------------------------------
    // Activities
    // -------------------------------------------------------------------------

    public async Task<IReadOnlyList<ActivityResponse>?> GetRecentActivitiesAsync()
        => await GetAsync<List<ActivityResponse>>("api/activities");

    public async Task<IReadOnlyList<ActivityResponse>?> GetAllActivitiesAsync()
        => await GetAsync<List<ActivityResponse>>("api/activities/all");

    public async Task<ActivityResponse?> CreateActivityAsync(SaveActivityRequest request)
        => await PostAsync<SaveActivityRequest, ActivityResponse>("api/activities", request);

    public async Task<bool> UpdateActivityAsync(Guid activityGuid, SaveActivityRequest request)
        => await PutAsync($"api/activities/{activityGuid}", request);

    public async Task<bool> DeleteActivityAsync(Guid activityGuid)
        => await DeleteAsync($"api/activities/{activityGuid}");

    // -------------------------------------------------------------------------
    // Partners
    // -------------------------------------------------------------------------

    public async Task<IReadOnlyList<PartnerResponse>?> GetPartnersAsync()
        => await GetAsync<List<PartnerResponse>>("api/partners");

    public async Task<PartnerResponse?> CreatePartnerAsync(SavePartnerRequest request)
        => await PostAsync<SavePartnerRequest, PartnerResponse>("api/partners", request);

    public async Task<bool> UpdatePartnerAsync(Guid partnerGuid, SavePartnerRequest request)
        => await PutAsync($"api/partners/{partnerGuid}", request);

    public async Task<bool> DeletePartnerAsync(Guid partnerGuid)
        => await DeleteAsync($"api/partners/{partnerGuid}");

    public async Task<bool> UpdatePartnerLastUsedAsync(Guid partnerGuid)
        => await PutAsync<object>($"api/partners/{partnerGuid}/last-used", new { });

    // STD Status
    public async Task<IReadOnlyList<STDStatusResponse>?> GetSTDHistoryAsync(Guid partnerGuid)
        => await GetAsync<List<STDStatusResponse>>($"api/partners/{partnerGuid}/std");

    public async Task<STDStatusResponse?> CreateSTDStatusAsync(Guid partnerGuid, SaveSTDStatusRequest request)
        => await PostAsync<SaveSTDStatusRequest, STDStatusResponse>($"api/partners/{partnerGuid}/std", request);

    public async Task<bool> UpdateSTDStatusAsync(Guid partnerGuid, Guid statusGuid, SaveSTDStatusRequest request)
        => await PutAsync($"api/partners/{partnerGuid}/std/{statusGuid}", request);

    public async Task<bool> DeleteSTDStatusAsync(Guid partnerGuid, Guid statusGuid)
        => await DeleteAsync($"api/partners/{partnerGuid}/std/{statusGuid}");

    // -------------------------------------------------------------------------
    // User Profile
    // -------------------------------------------------------------------------

    public async Task<UserProfileResponse?> GetProfileAsync()
        => await GetAsync<UserProfileResponse>("api/profile");

    public async Task<bool> SaveProfileAsync(SaveUserProfileRequest request)
        => await PutAsync("api/profile", request);

    // -------------------------------------------------------------------------
    // Lookups
    // -------------------------------------------------------------------------

    public async Task<IReadOnlyList<LookupItemResponse>?> GetLookupAsync(string tableName)
        => await GetAsync<List<LookupItemResponse>>($"api/lookup/{tableName}");

    public async Task<IReadOnlyList<LookupItemResponse>?> GetAllLookupAsync(string tableName)
        => await GetAsync<List<LookupItemResponse>>($"api/lookup/{tableName}/all");

    public async Task<bool> CreateLookupItemAsync(string tableName, LookupItemRequest request)
        => await PostVoidAsync($"api/lookup/{tableName}", request);

    public async Task<bool> UpdateLookupItemAsync(string tableName, int id, LookupItemRequest request)
        => await PutAsync($"api/lookup/{tableName}/{id}", request);

    public async Task<bool> DeactivateLookupItemAsync(string tableName, int id)
        => await PutAsync<object>($"api/lookup/{tableName}/{id}/deactivate", new { });

    public async Task<bool> ReactivateLookupItemAsync(string tableName, int id)
        => await PutAsync<object>($"api/lookup/{tableName}/{id}/reactivate", new { });

    // -------------------------------------------------------------------------
    // User account
    // -------------------------------------------------------------------------

    public async Task<bool> ChangeEmailAsync(ChangeEmailRequest request)
        => await PutAsync("api/auth/change-email", request);

    public async Task<bool> ChangePasswordAsync(ChangePasswordRequest request)
        => await PutAsync("api/auth/change-password", request);

    public async Task<bool> DeleteAccountAsync()
        => await DeleteAsync("api/user");

    // -------------------------------------------------------------------------
    // Admin
    // -------------------------------------------------------------------------

    public async Task<bool> AdminChangeEmailAsync(AdminChangeEmailRequest request)
        => await PutAsync("api/admin/change-email", request);

    public async Task<AdminDashboardResponse?> GetAdminDashboardAsync()
        => await GetAsync<AdminDashboardResponse>("api/admin/dashboard");

    public async Task<IReadOnlyList<AdminUserResponse>?> GetAdminUsersAsync()
        => await GetAsync<List<AdminUserResponse>>("api/admin/users");

    public async Task<bool> AdminDeleteUserAsync(Guid userGuid)
        => await DeleteAsync($"api/admin/users/{userGuid}");

    public async Task<bool> AdminUnlockUserAsync(Guid userGuid)
        => await PutAsync<object>($"api/admin/users/{userGuid}/unlock", new { });

    // -------------------------------------------------------------------------
    // HTTP helpers
    // -------------------------------------------------------------------------

    private async Task<T?> GetAsync<T>(string url, bool requiresAuth = true)
    {
        try
        {
            using var request = BuildRequest(HttpMethod.Get, url, requiresAuth);
            using var response = await http.SendAsync(request);
            if (!response.IsSuccessStatusCode)
            {
                await SetErrorAsync(response);
                return default;
            }
            session.ResetIdleTimer();
            return await response.Content.ReadFromJsonAsync<T>();
        }
        catch (Exception ex) { LastError = ex.Message; return default; }
    }

    private async Task<TResponse?> PostAsync<TRequest, TResponse>(
        string url, TRequest body, bool requiresAuth = true)
    {
        try
        {
            using var request = BuildRequest(HttpMethod.Post, url, requiresAuth);
            request.Content = JsonContent.Create(body);
            using var response = await http.SendAsync(request);
            if (!response.IsSuccessStatusCode)
            {
                await SetErrorAsync(response);
                return default;
            }
            session.ResetIdleTimer();
            return await response.Content.ReadFromJsonAsync<TResponse>();
        }
        catch (Exception ex) { LastError = ex.Message; return default; }
    }

    private async Task<bool> PostVoidAsync<TRequest>(string url, TRequest body)
    {
        try
        {
            using var request = BuildRequest(HttpMethod.Post, url);
            request.Content = JsonContent.Create(body);
            using var response = await http.SendAsync(request);
            if (!response.IsSuccessStatusCode) { await SetErrorAsync(response); return false; }
            session.ResetIdleTimer();
            return true;
        }
        catch (Exception ex) { LastError = ex.Message; return false; }
    }

    private async Task<bool> PutAsync<TRequest>(string url, TRequest body)
    {
        try
        {
            using var request = BuildRequest(HttpMethod.Put, url);
            request.Content = JsonContent.Create(body);
            using var response = await http.SendAsync(request);
            if (!response.IsSuccessStatusCode) { await SetErrorAsync(response); return false; }
            session.ResetIdleTimer();
            return true;
        }
        catch (Exception ex) { LastError = ex.Message; return false; }
    }

    private async Task<bool> DeleteAsync(string url)
    {
        try
        {
            using var request = BuildRequest(HttpMethod.Delete, url);
            using var response = await http.SendAsync(request);
            if (!response.IsSuccessStatusCode) { await SetErrorAsync(response); return false; }
            session.ResetIdleTimer();
            return true;
        }
        catch (Exception ex) { LastError = ex.Message; return false; }
    }

    private HttpRequestMessage BuildRequest(HttpMethod method, string url, bool requiresAuth = true)
    {
        var request = new HttpRequestMessage(method, url);
        if (requiresAuth && session.IsAuthenticated)
            request.Headers.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", session.Jwt);
        return request;
    }

    private async Task SetErrorAsync(HttpResponseMessage response)
    {
        try
        {
            var error = await response.Content.ReadFromJsonAsync<ErrorResponse>();
            LastError = error?.Message ?? response.ReasonPhrase ?? "An error occurred.";
        }
        catch { LastError = response.ReasonPhrase ?? "An error occurred."; }
    }
}
