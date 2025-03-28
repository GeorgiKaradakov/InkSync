using Microsoft.AspNetCore.Identity;

namespace InkSync.Application.Utils;

internal static class PasswordHasher
{
    private static readonly PasswordHasher<object> _passwordHasher = new();

    public static string Hash(string pass)
    {
        return _passwordHasher.HashPassword(null, pass);
    }

    public static bool verify(string pass, string passHash)
    {
        return _passwordHasher.VerifyHashedPassword(null, passHash, pass)
            == PasswordVerificationResult.Success;
    }
}
