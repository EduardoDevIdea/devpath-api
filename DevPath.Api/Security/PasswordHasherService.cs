using Microsoft.AspNetCore.Identity;

namespace DevPath.Api.Security;

public interface IPasswordHasherService
{
    string Hash(string password);
    bool Verify(string hashedPassword, string providedPassword);
}

/// <summary>
/// Hash e validação de senhas com PBKDF2 via PasswordHasher do ASP.NET Core.
/// </summary>
public class PasswordHasherService : IPasswordHasherService
{
    private static readonly object DummyUser = new();
    private readonly PasswordHasher<object> _hasher = new();

    public string Hash(string password)
        => _hasher.HashPassword(DummyUser, password);

    public bool Verify(string hashedPassword, string providedPassword)
    {
        if (string.IsNullOrWhiteSpace(hashedPassword) || string.IsNullOrEmpty(providedPassword))
            return false;

        var result = _hasher.VerifyHashedPassword(DummyUser, hashedPassword, providedPassword);
        return result is PasswordVerificationResult.Success or PasswordVerificationResult.SuccessRehashNeeded;
    }
}
