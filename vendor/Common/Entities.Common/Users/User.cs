using System.ComponentModel.DataAnnotations;

namespace Entities.Common.Users;

public class User : IEntity
{
    public int Id { get; set; }
    public string Username { get; set; } = null!;
    public string Password { get; set; } = null!;
    public string FullName { get; set; } = null!;
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public bool Enabled { get; set; }
    [Display(Name = Glossary.UserType)]
    public UserType UserType { get; set; }
}
