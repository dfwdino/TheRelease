using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Releases.Application;
using Releases.Application.Interfaces.Services;
using Releases.Api.Configuration;
using Releases.Infrastructure;

// By default the JWT middleware remaps standard claim names to long WS-Federation URIs
// (e.g. "sub" → ClaimTypes.NameIdentifier). Clearing the map preserves the original
// short names so User.FindFirstValue(JwtRegisteredClaimNames.Sub) works correctly.
JsonWebTokenHandler.DefaultInboundClaimTypeMap.Clear();

var builder = WebApplication.CreateBuilder(args);

// ---------------------------------------------------------------------------
// Infrastructure + Application services
// ---------------------------------------------------------------------------
var connectionString = builder.Configuration.GetConnectionString("Releases")
    ?? throw new InvalidOperationException("Connection string 'Releases' is not configured.");

builder.Services.AddInfrastructure(connectionString);
builder.Services.AddApplication();

// JwtService lives in the Api project because it depends on the JWT NuGet package.
// Register it here so the DI container resolves IJwtService for AuthService.
builder.Services.AddSingleton<IJwtService, JwtService>();

// ---------------------------------------------------------------------------
// JWT Bearer authentication
// ---------------------------------------------------------------------------
var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException("Jwt:Key is not configured.");

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey         = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            ValidateIssuer           = true,
            ValidIssuer              = builder.Configuration["Jwt:Issuer"],
            ValidateAudience         = true,
            ValidAudience            = builder.Configuration["Jwt:Audience"],
            ValidateLifetime         = true,
            // Zero clock skew -- the 30-minute session timeout on the client
            // must align exactly with token expiry on the server.
            ClockSkew                = TimeSpan.Zero,
        };
    });

builder.Services.AddAuthorization();

// ---------------------------------------------------------------------------
// CORS -- only the Blazor WASM origin is allowed
// ---------------------------------------------------------------------------
var allowedOrigin = builder.Configuration["Cors:AllowedOrigin"]
    ?? throw new InvalidOperationException("Cors:AllowedOrigin is not configured.");

builder.Services.AddCors(options =>
{
    options.AddPolicy("BlazorClient", policy =>
        policy.WithOrigins(allowedOrigin)
              .AllowAnyHeader()
              .AllowAnyMethod());
});

builder.Services.AddControllers();

var app = builder.Build();

app.UseHttpsRedirection();
app.UseCors("BlazorClient");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
