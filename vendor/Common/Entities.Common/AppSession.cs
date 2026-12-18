namespace Entities.Common;

public class AppSession
{
    public int Id { get; set; }
    public string Key { get; set; } = null!;
    public bool Authenticated { get; set; }
    public string Agent { get; set; } = null!;
    public string Host { get; set; } = null!;
    public string Username { get; set; } = null!;
    public DateTime Started { get; set; }
    public DateTime LastAccess { get; set; }
    public string ExtraInfo { get; set; } = null!;
}