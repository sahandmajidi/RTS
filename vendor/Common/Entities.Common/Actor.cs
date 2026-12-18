using Entities.Common.Users;

namespace Entities.Common;

public class Actor
{
    public bool IsAuthenticated { get; set; }
    public int UserId { get; set; }
    public string FullName { get; set; } = null!;
    public UserType UserType { get; set; }
}