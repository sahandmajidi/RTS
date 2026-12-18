namespace Entities.Common.Security;

public static class HashPassword
{
    private const int WorkFactor = 12;

    public static string Hash(string username, string plainPassword)
    {
        var salt = BCrypt.Net.BCrypt.GenerateSalt(WorkFactor);
        return BCrypt.Net.BCrypt.HashPassword(plainPassword, salt);
    }

    public static bool Verify(string username, string plainPassword, string hashedPassword)
    {
        return BCrypt.Net.BCrypt.Verify(plainPassword, hashedPassword);
    }
}
