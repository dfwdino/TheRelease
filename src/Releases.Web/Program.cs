using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Releases.Web;
using Releases.Web.Services;
using Releases.Web.State;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// ---------------------------------------------------------------------------
// API HttpClient -- points at the Releases.Api base URL.
// Override ApiBaseUrl in wwwroot/appsettings.json for each environment.
// ---------------------------------------------------------------------------
var apiBaseUrl = builder.Configuration["ApiBaseUrl"] ?? "https://localhost:7100/";
builder.Services.AddScoped(_ => new HttpClient { BaseAddress = new Uri(apiBaseUrl) });

// ---------------------------------------------------------------------------
// Singleton services -- one instance for the entire browser session.
// Singleton is correct in Blazor WASM (single user per tab).
// ---------------------------------------------------------------------------

// Holds JWT + Key2 in memory. Manages the 30-min idle timeout timer.
builder.Services.AddSingleton<SessionStateService>();

// Decrypted in-memory data store populated after login.
builder.Services.AddSingleton<AppState>();

// AES-256 + PBKDF2 -- runs entirely in managed .NET WASM, no JS interop.
builder.Services.AddSingleton<IClientEncryptionService, ClientEncryptionService>();

// ---------------------------------------------------------------------------
// Scoped services
// ---------------------------------------------------------------------------
builder.Services.AddScoped<ApiClientService>();
builder.Services.AddScoped<DataLoaderService>();

await builder.Build().RunAsync();
