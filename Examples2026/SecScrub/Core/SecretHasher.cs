using System.Security.Cryptography;
using System.Text;

namespace SecScrub.Core;

public static class SecretHasher
{
    public const string HashPrefix = "hash";

    public const int HashLength = 10;

    /// <summary>
    /// Returns the first <see cref="HashLength"/> lowercase hex characters of
    /// SHA256(salt + secret). The salt is prepended to the secret.
    /// </summary>
    public static string Compute(string secret, string salt)
    {
        byte[] input = Encoding.UTF8.GetBytes(salt + secret);
        byte[] hash = SHA256.HashData(input);
        return Convert.ToHexString(hash).Substring(0, HashLength).ToLowerInvariant();
    }

    public static string HashMask(string secret, string salt)
    {
        return $"<{HashPrefix}:{Compute(secret, salt)}>";
    }

    public static string StarMask(string secret)
    {
        return new string('*', secret.Length);
    }
}
