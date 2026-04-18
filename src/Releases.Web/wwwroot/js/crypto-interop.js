// crypto-interop.js
// PBKDF2-SHA256 key derivation via the browser's native Web Crypto API.
// Running this natively is dramatically faster than managed .NET WASM crypto
// because SubtleCrypto uses the browser's hardware-accelerated implementation.
window.cryptoInterop = {
    deriveKey1: async function (password, saltBase64, iterations, keyBytes) {
        const enc         = new TextEncoder();
        const keyMaterial = await crypto.subtle.importKey(
            'raw', enc.encode(password), 'PBKDF2', false, ['deriveBits']);

        const salt = Uint8Array.from(atob(saltBase64), c => c.charCodeAt(0));

        const bits = await crypto.subtle.deriveBits(
            { name: 'PBKDF2', salt: salt, iterations: iterations, hash: 'SHA-256' },
            keyMaterial, keyBytes * 8);

        // Return as Base64 so C# can decode it with Convert.FromBase64String.
        return btoa(String.fromCharCode(...new Uint8Array(bits)));
    }
};
