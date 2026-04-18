namespace Releases.Web.Services;

/// <summary>
/// Holds all in-memory session data for the authenticated user.
/// Lives as a singleton in Blazor WASM (one user per browser tab).
///
/// Security model:
///   - JWT and Key2 are ONLY ever stored here -- never written to localStorage,
///     sessionStorage, cookies, or anywhere outside this object.
///   - Clearing this object (on logout or timeout) is the complete logout action.
///
/// Session timeout:
///   - A 30-minute idle timer is implemented using System.Threading.Timer.
///   - No JavaScript interop required -- runs entirely in the .NET WASM runtime.
///   - Every user interaction that touches the API calls ResetIdleTimer().
///   - When the timer fires, OnSessionExpired is raised and the UI navigates to /login.
/// </summary>
public sealed class SessionStateService : IDisposable
{
    // -------------------------------------------------------------------------
    // Events -- subscribe in components to react to session changes
    // -------------------------------------------------------------------------

    // Fired when login completes -- use to trigger navigation away from /login.
    public event Action? OnLogin;

    // Fired when the session ends (logout or idle timeout).
    public event Action? OnSessionExpired;

    // Fired when any session property changes -- use for reactive UI updates.
    public event Action? OnChange;

    // -------------------------------------------------------------------------
    // Session data -- all null/empty when logged out
    // -------------------------------------------------------------------------

    public bool IsAuthenticated => !string.IsNullOrEmpty(Jwt);

    // JWT Bearer token. Sent as Authorization header on every API call.
    public string Jwt { get; private set; } = string.Empty;

    // AES-256 Key2, decrypted client-side on login. Used for all blob encrypt/decrypt.
    // 32 bytes. Cleared to zeros on logout for extra safety.
    public byte[] Key2 { get; private set; } = [];

    public string Email { get; private set; } = string.Empty;
    public Guid UserGuid { get; private set; }

    public bool IsAdmin { get; private set; }

    // -------------------------------------------------------------------------
    // Idle timeout -- 30 minutes, no JS interop
    // -------------------------------------------------------------------------

    private Timer? _idleTimer;
    private static readonly TimeSpan IdleTimeout = TimeSpan.FromMinutes(30);

    public void SetUserSession(string jwt, byte[] key2, string email, Guid userGuid)
    {
        Jwt      = jwt;
        Key2     = key2;
        Email    = email;
        UserGuid = userGuid;
        IsAdmin  = false;

        StartIdleTimer();
        OnLogin?.Invoke();
        NotifyChanged();
    }

    public void SetAdminSession(string jwt, string email, Guid adminGuid)
    {
        Jwt      = jwt;
        Key2     = [];      // admin has no encryption keys
        Email    = email;
        UserGuid = adminGuid;
        IsAdmin  = true;

        StartIdleTimer();
        OnLogin?.Invoke();
        NotifyChanged();
    }

    // Called by ApiClientService after every successful API call.
    public void ResetIdleTimer()
    {
        // Change() resets the timer without allocating a new one.
        _idleTimer?.Change(IdleTimeout, Timeout.InfiniteTimeSpan);
    }

    public void UpdateEmail(string newEmail)
    {
        Email = newEmail;
        NotifyChanged();
    }

    public void Logout()
    {
        ClearSession();
        OnSessionExpired?.Invoke();
        NotifyChanged();
    }

    // -------------------------------------------------------------------------
    // Internal helpers
    // -------------------------------------------------------------------------

    private void StartIdleTimer()
    {
        // Dispose any existing timer before creating a new one.
        _idleTimer?.Dispose();

        // Timer fires once after IdleTimeout, then stops (Timeout.InfiniteTimeSpan period).
        // The callback runs on a thread pool thread in WASM, which is fine -- we just
        // raise the event and let the UI thread handle navigation.
        _idleTimer = new Timer(_ =>
        {
            ClearSession();
            OnSessionExpired?.Invoke();
            NotifyChanged();
        }, null, IdleTimeout, Timeout.InfiniteTimeSpan);
    }

    private void ClearSession()
    {
        Jwt      = string.Empty;
        Email    = string.Empty;
        UserGuid = Guid.Empty;
        IsAdmin  = false;

        // Zero out Key2 bytes before clearing the array reference.
        // This minimises the window where the key exists in GC-managed memory.
        if (Key2.Length > 0)
        {
            Array.Clear(Key2, 0, Key2.Length);
            Key2 = [];
        }

        _idleTimer?.Dispose();
        _idleTimer = null;
    }

    private void NotifyChanged() => OnChange?.Invoke();

    public void Dispose() => ClearSession();
}
