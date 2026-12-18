using Entities.Common.Users;

namespace Services.Common.Users;

public interface IEditUser
{
    public void Respond(Request request);

    public class Request
    {
        public int Id { get; set; }
        public string UserName { get; set; } = "";
        public string Password { get; set; } = "";
        public bool Enabled { get; set; }
        public string FullName { get; set; } = "";
        public string Email { get; set; } = "";
        public string Phone { get; set; } = "";
        public UserType UserType { get; set; }
    }
}