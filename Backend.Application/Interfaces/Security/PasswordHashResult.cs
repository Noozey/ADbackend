namespace Backend.Application.Interfaces.Security;

public sealed record PasswordHashResult(string Salt, string Hash);
