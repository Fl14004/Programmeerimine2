using System.Security.Cryptography;
namespace Projektijuhtimine.Application.Authentication;
public static class PasswordHelper
{
    private const int SaltSize = 16, HashSize = 32, Iterations = 100_000;
    public static string Hash(string password)
    {
        var salt = RandomNumberGenerator.GetBytes(SaltSize);
        var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, HashSize);
        return Convert.ToBase64String(salt.Concat(hash).ToArray());
    }
    public static bool Verify(string password, string encoded)
    {
        try {
            var bytes = Convert.FromBase64String(encoded);
            if (bytes.Length != SaltSize + HashSize) return false;
            var salt = bytes[..SaltSize]; var expected = bytes[SaltSize..];
            var actual = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, HashSize);
            return CryptographicOperations.FixedTimeEquals(expected, actual);
        } catch { return false; }
    }
}
