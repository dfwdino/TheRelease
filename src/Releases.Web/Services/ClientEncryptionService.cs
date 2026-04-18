using System.Security.Cryptography;
using System.Text;
using Microsoft.JSInterop;
using Org.BouncyCastle.Crypto.Engines;
using Org.BouncyCastle.Crypto.Modes;
using Org.BouncyCastle.Crypto.Parameters;

namespace Releases.Web.Services;

/// <summary>
/// Client-side cryptography for Blazor WASM.
///
/// Key derivation uses the browser's native Web Crypto API (SubtleCrypto.deriveBits)
/// via JS interop -- this is hardware-accelerated and orders of magnitude faster than
/// managed .NET WASM crypto for PBKDF2.
///
/// AES-256-GCM encryption uses BouncyCastle (pure C#) because System.Security.Cryptography
/// symmetric ciphers are not supported in .NET 10 Blazor WASM.
///
/// Algorithm choices:
///   Key derivation : PBKDF2-SHA256, 100,000 iterations via SubtleCrypto
///   Data encryption: AES-256-GCM via BouncyCastle (authenticated encryption)
///   Nonce          : 12-byte random nonce prepended to every ciphertext
///   Auth tag       : 16-byte GCM tag appended after nonce
///   Auth verifier  : SHA-256(key1) -- one-way, server verifies without knowing key1
///
/// Ciphertext layout: [12-byte nonce][16-byte auth tag][N-byte ciphertext]
/// </summary>
public sealed class ClientEncryptionService(IJSRuntime js) : IClientEncryptionService
{
    private const int Pbkdf2Iterations = 100_000;
    private const int KeyBytes         = 32;   // AES-256
    private const int SaltBytes        = 16;
    private const int NonceBytes       = 12;   // 96-bit GCM nonce
    private const int TagBits          = 128;  // 128-bit GCM auth tag
    private const int TagBytes         = TagBits / 8;

    // -------------------------------------------------------------------------
    // Key generation / derivation
    // -------------------------------------------------------------------------

    public string GenerateSalt()
        => Convert.ToBase64String(RandomNumberGenerator.GetBytes(SaltBytes));

    public byte[] GenerateKey2()
        => RandomNumberGenerator.GetBytes(KeyBytes);

    /// <summary>
    /// Derives Key1 from the user's password using PBKDF2-SHA256 via the browser's
    /// native SubtleCrypto API. This is fast (hardware-accelerated) and non-blocking.
    /// </summary>
    public async Task<byte[]> DeriveKey1Async(string password, string saltBase64)
    {
        var base64 = await js.InvokeAsync<string>(
            "cryptoInterop.deriveKey1", password, saltBase64, Pbkdf2Iterations, KeyBytes);
        return Convert.FromBase64String(base64);
    }

    public string ComputeAuthVerifier(byte[] key1)
        => Convert.ToBase64String(SHA256.HashData(key1));

    // -------------------------------------------------------------------------
    // Key2 wrap / unwrap
    // -------------------------------------------------------------------------

    public string  EncryptKey2(byte[] key2, byte[] key1) => EncryptBytes(key2, key1);
    public byte[]  DecryptKey2(string encryptedKey2Base64, byte[] key1)
        => DecryptToBytes(encryptedKey2Base64, key1);

    // -------------------------------------------------------------------------
    // Data blob encryption / decryption
    // -------------------------------------------------------------------------

    public string Encrypt(string plaintext, byte[] key2)
        => EncryptBytes(Encoding.UTF8.GetBytes(plaintext), key2);

    public string Decrypt(string ciphertextBase64, byte[] key2)
        => Encoding.UTF8.GetString(DecryptToBytes(ciphertextBase64, key2));

    // -------------------------------------------------------------------------
    // AES-256-GCM via BouncyCastle (pure C# -- runs in WASM)
    // -------------------------------------------------------------------------

    private static string EncryptBytes(byte[] plaintext, byte[] key)
    {
        byte[] nonce = RandomNumberGenerator.GetBytes(NonceBytes);

        var cipher = new GcmBlockCipher(new AesEngine());
        cipher.Init(forEncryption: true,
            new AeadParameters(new KeyParameter(key), TagBits, nonce));

        byte[] output = new byte[cipher.GetOutputSize(plaintext.Length)];
        int    len    = cipher.ProcessBytes(plaintext, 0, plaintext.Length, output, 0);
        cipher.DoFinal(output, len);

        // BouncyCastle appends the tag to the ciphertext output.
        // output = [N-byte ciphertext][16-byte tag]
        // We store as: [12 nonce][16 tag][N ciphertext] for clarity.
        int ctLen   = output.Length - TagBytes;
        byte[] result = new byte[NonceBytes + TagBytes + ctLen];
        Buffer.BlockCopy(nonce,  0,      result, 0,                     NonceBytes);
        Buffer.BlockCopy(output, ctLen,  result, NonceBytes,            TagBytes);   // tag (last 16 bytes)
        Buffer.BlockCopy(output, 0,      result, NonceBytes + TagBytes, ctLen);      // ciphertext

        return Convert.ToBase64String(result);
    }

    private static byte[] DecryptToBytes(string base64, byte[] key)
    {
        byte[] combined = Convert.FromBase64String(base64);

        if (combined.Length <= NonceBytes + TagBytes)
            throw new CryptographicException("Ciphertext is too short to be valid.");

        byte[] nonce      = combined[..NonceBytes];
        byte[] tag        = combined[NonceBytes..(NonceBytes + TagBytes)];
        byte[] ciphertext = combined[(NonceBytes + TagBytes)..];

        // BouncyCastle expects [ciphertext][tag] concatenated for decryption.
        byte[] ctWithTag = new byte[ciphertext.Length + TagBytes];
        Buffer.BlockCopy(ciphertext, 0, ctWithTag, 0,              ciphertext.Length);
        Buffer.BlockCopy(tag,        0, ctWithTag, ciphertext.Length, TagBytes);

        var cipher = new GcmBlockCipher(new AesEngine());
        cipher.Init(forEncryption: false,
            new AeadParameters(new KeyParameter(key), TagBits, nonce));

        byte[] plaintext = new byte[cipher.GetOutputSize(ctWithTag.Length)];
        int    len       = cipher.ProcessBytes(ctWithTag, 0, ctWithTag.Length, plaintext, 0);
        cipher.DoFinal(plaintext, len);

        return plaintext;
    }
}
