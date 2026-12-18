using Entities.Common.Security;
using Entities.Common.Users;

namespace Services.Common.Users;

public class AddUser(IDb db) : IAddUser
{
    public User Respond(IAddUser.Request request)
    {
        ValidatePassword(request.Password);

        if (!Enum.IsDefined(request.UserType))
            throw new Exception("نوع کاربر معتبر نیست");

        var isUserExist =  db.Query<User>().Any(i => i.Username.Equals(request.UserName));

        if (isUserExist)
            throw new Exception("کاربر تعریف شده‌است");
        
        var user = new User
        {
            Username = request.UserName,
            Password = HashPassword.Hash(request.UserName, request.Password),
            Enabled = request.Enabled,
            FullName = request.FullName,
            Email = request.Email,
            Phone = request.Phone,
            UserType = request.UserType
        };

        var addedUser = db.Set<User>().Add(user).Entity;
        db.Save();

        return addedUser;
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
