using System.ComponentModel.DataAnnotations;
using Entities.Common.Users;
using Microsoft.AspNetCore.Mvc;
using RTS.Pages.App;
using Services.Common.Users;

namespace RTS.Pages.App.Users;

public class IndexModel(IGetAllUsers getAllUsers, IAddUser addUser, IEditUser editUser) : RtsPermissionPageModel
{
    protected override string RequiredPermission => "rts.users.manage";
    public List<User> Users { get; private set; } = [];

    [BindProperty(SupportsGet = true)]
    public int? EditId { get; set; }

    [BindProperty]
    public NewUserInput NewUser { get; set; } = new() { Enabled = true, UserType = UserType.ContentManager };

    [BindProperty]
    public EditUserInput EditUser { get; set; } = new();

    public void OnGet()
    {
        LoadUsers();

        if (EditId is int editId)
        {
            var user = Users.FirstOrDefault(item => item.Id == editId);
            if (user is not null)
            {
                EditUser = new EditUserInput
                {
                    Id = user.Id,
                    UserName = user.Username,
                    FullName = user.FullName,
                    Email = user.Email ?? string.Empty,
                    Phone = user.Phone ?? string.Empty,
                    Enabled = user.Enabled,
                    UserType = user.UserType
                };
            }
        }
    }

    public IActionResult OnPostAdd()
    {
        if (!ModelState.IsValid)
        {
            LoadUsers();
            return Page();
        }

        try
        {
            addUser.Respond(new IAddUser.Request
            {
                UserName = NewUser.UserName.Trim(),
                Password = NewUser.Password,
                FullName = NewUser.FullName.Trim(),
                Email = NewUser.Email.Trim(),
                Phone = NewUser.Phone.Trim(),
                Enabled = NewUser.Enabled,
                UserType = NewUser.UserType
            });
            TempData["SuccessMessage"] = "کاربر جدید با موفقیت ایجاد شد.";
            return RedirectToPage();
        }
        catch (Exception exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            LoadUsers();
            return Page();
        }
    }

    public IActionResult OnPostEdit()
    {
        if (!ModelState.IsValid)
        {
            LoadUsers();
            return Page();
        }

        try
        {
            editUser.Respond(new IEditUser.Request
            {
                Id = EditUser.Id,
                UserName = EditUser.UserName.Trim(),
                Password = EditUser.Password,
                FullName = EditUser.FullName.Trim(),
                Email = EditUser.Email.Trim(),
                Phone = EditUser.Phone.Trim(),
                Enabled = EditUser.Enabled,
                UserType = EditUser.UserType
            });
            TempData["SuccessMessage"] = "اطلاعات کاربر به‌روزرسانی شد.";
            return RedirectToPage();
        }
        catch (Exception exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            EditId = EditUser.Id;
            LoadUsers();
            return Page();
        }
    }

    private void LoadUsers() => Users = getAllUsers.Respond();

    public sealed class NewUserInput
    {
        [Required(ErrorMessage = "نام کاربری الزامی است.")]
        public string UserName { get; set; } = string.Empty;
        [Required(ErrorMessage = "رمز عبور الزامی است.")]
        public string Password { get; set; } = string.Empty;
        [Required(ErrorMessage = "نام کامل الزامی است.")]
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public bool Enabled { get; set; }
        public UserType UserType { get; set; }
    }

    public sealed class EditUserInput
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "نام کاربری الزامی است.")]
        public string UserName { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        [Required(ErrorMessage = "نام کامل الزامی است.")]
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public bool Enabled { get; set; }
        public UserType UserType { get; set; }
    }
}
