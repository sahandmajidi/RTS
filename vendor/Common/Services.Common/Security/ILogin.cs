using Entities.Common;

namespace Services.Common.Security;

public interface ILogin
{
    public Actor Respond(string username, string password, string ipAddress, string userAgent);
}
