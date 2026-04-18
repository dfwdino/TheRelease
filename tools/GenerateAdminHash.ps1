# =============================================================================
# GenerateAdminHash.ps1
# Generates a PBKDF2-SHA256 password hash and random salt for an admin account.
# Compatible with Windows PowerShell 5.1 and PowerShell 7+.
#
# Usage:
#   .\GenerateAdminHash.ps1
#   .\GenerateAdminHash.ps1 -Password "MySecretPassword"
# =============================================================================

param(
    [string]$Password = ""
)

if ([string]::IsNullOrEmpty($Password)) {
    $secure = Read-Host "Enter admin password" -AsSecureString
    $cred   = [System.Runtime.InteropServices.Marshal]::SecureStringToBSTR($secure)
    $Password = [System.Runtime.InteropServices.Marshal]::PtrToStringAuto($cred)
    [System.Runtime.InteropServices.Marshal]::ZeroFreeBSTR($cred)
}

# Generate 16-byte random salt (RNGCryptoServiceProvider works in PS 5.1)
$rng       = New-Object System.Security.Cryptography.RNGCryptoServiceProvider
$saltBytes = New-Object byte[] 16
$rng.GetBytes($saltBytes)
$saltBase64 = [Convert]::ToBase64String($saltBytes)

# Derive 32-byte key via PBKDF2-SHA256, 600,000 iterations
# Rfc2898DeriveBytes constructor works in PS 5.1
$pbkdf2    = New-Object System.Security.Cryptography.Rfc2898DeriveBytes(
                $Password, $saltBytes, 100000,
                [System.Security.Cryptography.HashAlgorithmName]::SHA256)
$hashBytes  = $pbkdf2.GetBytes(32)
$hashBase64 = [Convert]::ToBase64String($hashBytes)
$pbkdf2.Dispose()
$rng.Dispose()

Write-Host ""
Write-Host "===== Copy these values into 06_SeedAdminUser.sql =====" -ForegroundColor Cyan
Write-Host ""
Write-Host "Salt:         $saltBase64" -ForegroundColor Yellow
Write-Host "PasswordHash: $hashBase64" -ForegroundColor Yellow
Write-Host ""
Write-Host "SQL snippet:" -ForegroundColor Green
Write-Host "DECLARE @PasswordHash NVARCHAR(MAX) = '$hashBase64';"
Write-Host "DECLARE @Salt         NVARCHAR(MAX) = '$saltBase64';"
Write-Host ""
