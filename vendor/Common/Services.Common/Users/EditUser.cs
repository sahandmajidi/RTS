using Entities.Common;
using Entities.Common.Security;
using Entities.Common.Users;

namespace Services.Common.Users;

public class EditUser(IDb db) : IEditUser
{
    public void Respond(IEditUser.Request request)
    {
        var user = db.Set<User>().GetById(request.Id);

        if (user is null)
            throw new Exception("کاربر موجود نیست");

        if (string.IsNullOrWhiteSpace(request.UserName))
            throw new Exception("نام کاربری وارد نشده است");

        if (!Enum.IsDefined(request.UserType))
            throw new Exception("نوع کاربر معتبر نیست");

        var isUserExist = db.Query<User>().Any(i => i.Username.Equals(request.UserName) && i.Id != request.Id);

        if (isUserExist)
            throw new Exception("کاربر تعریف شده‌است");

        var passwordChanged = !string.IsNullOrEmpty(request.Password);
        if (passwordChanged)
        {
            ValidatePassword(request.Password);
            user.Password = HashPassword.Hash(request.UserName, request.Password);
        }

        // Sessions store the username and actor type, so sync renames and revoke stale roles.
        var sessions = db.Set<AppSession>().Where(s => s.Username == user.Username).ToList();
        var userTypeChanged = user.UserType != request.UserType;
        var accountDisabled = user.Enabled && !request.Enabled;

        foreach (var session in sessions)
        {
            session.Username = request.UserName;
            if (userTypeChanged || accountDisabled || passwordChanged)
                session.Authenticated = false;
        }

        user.Username = request.UserName;
        user.FullName = request.FullName;
        user.Email = request.Email;
        user.Phone = request.Phone;
        user.UserType = request.UserType;
        user.Enabled = request.Enabled;
        
        db.Save();
        
    }

    private static void ValidatePassword(string password)
    {
        if (string.IsNullOrWhiteSpace(password) || password.Length < 8)
            throw new Exception("رمز عبور باید حداقل ۸ کاراکتر باشد");

        if (!password.Any(char.IsUpper))
            throw new Exception("رمز عبور باید حداقل یک حرف بزرگ داشته باشد");

        if (!password.Any(char.IsDigit))
            throw new Exception("رمز عبور باید حداقل یک عدد داشته باشد");
    }
}
