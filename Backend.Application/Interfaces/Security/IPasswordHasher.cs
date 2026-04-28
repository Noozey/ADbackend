namespace Backend.Application.Interfaces.Security;

public interface IPasswordHasher
{
    PasswordHashResult HashPassword(string password);

    bool VerifyPassword(string password, string salt, string hash);
}
