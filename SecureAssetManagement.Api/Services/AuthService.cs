using Microsoft.AspNetCore.Identity;
using SecureAssetManagement.Api.Models;

namespace SecureAssetManagement.Api.Services;

public class AuthService
{
    private readonly PasswordHasher<User> _passwordHasher;

    public AuthService()
    {
        _passwordHasher = new PasswordHasher<User>();
    }

    public string HashPassword(User user, string password)
    {
        return _passwordHasher.HashPassword(user, password);
    }

    public bool VerifyPassword(User user, string password)
    {
        var result = _passwordHasher.VerifyHashedPassword(
            user,
            user.PasswordHash,
            password
        );

        return result != PasswordVerificationResult.Failed;
    }
}