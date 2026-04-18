namespace Releases.Web.Services;

/// <summary>
/// Client-side cryptographic operations. Runs entirely in Blazor WASM.
/// The server never sees any of the inputs or outputs of these methods
/// except for the final encrypted blobs and the AuthVerifier.
///
/// Key lifecycle:
///   Registration:
///     1. GenerateSalt()          -- new random PBKDF2 salt
///     2. DeriveKey1(password, salt)   -- ephemeral, never stored
///     3. GenerateKey2()          -- new random AES-256 data key
///     4. EncryptKey2(key2, key1)      -- stored in DB (server can't read it)
///     5. ComputeAuthVerifier(key1)    -- SHA-256(key1), stored in DB for login
///     6. Send { salt, encryptedKey2, authVerifier } to server
///
///   Login:
///     1. GetSalt from server
///     2. DeriveKey1(password, salt)   -- ephemeral, stays in WASM memory
///     3. ComputeAuthVerifier(key1)    -- sent to server for verification
///     4. Server verifies, returns encryptedKey2
///     5. DecryptKey2(encryptedKey2, key1)  -- key2 held in SessionState
///     6. All blob encrypt/decrypt uses key2 from that point on
/// </summary>
public interface IClientEncryptionService
{
    // Generates a cryptographically random 16-byte salt, returned as Base64.
    string GenerateSalt();

    // Generates a cryptographically random 32-byte AES-256 key, returned as bytes.
    byte[] GenerateKey2();

    // PBKDF2-SHA256, 100,000 iterations, 32-byte output via browser Web Crypto API.
    // This is the only place the user's password is processed -- it never leaves this method.
    Task<byte[]> DeriveKey1Async(string password, string saltBase64);

    // SHA-256(key1) -- a one-way fingerprint sent to the server for login verification.
    // The server cannot derive key1 from this value.
    string ComputeAuthVerifier(byte[] key1);

    // Encrypts key2 with key1 using AES-256-CBC + PKCS7 padding.
    // Returns Base64(IV + ciphertext) -- the IV is prepended so DecryptKey2 can extract it.
    string EncryptKey2(byte[] key2, byte[] key1);

    // Decrypts encryptedKey2 using key1. Returns the raw 32-byte key2.
    // Throws CryptographicException if key1 is wrong (wrong password).
    byte[] DecryptKey2(string encryptedKey2Base64, byte[] key1);

    // Encrypts any plaintext string (JSON blob) using key2.
    // Returns Base64(IV + ciphertext). A fresh random IV is generated per call.
    string Encrypt(string plaintext, byte[] key2);

    // Decrypts a Base64(IV + ciphertext) string using key2.
    string Decrypt(string ciphertextBase64, byte[] key2);
}
