namespace Web.Common.Sessions;

public interface ICookieService
{
    public void Append(string sessionId);
    public void RemoveAllSessionsForUser(string username);
    public void Remove();
    public string? Get();
}