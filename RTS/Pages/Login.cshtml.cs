using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Services.Common.Security;

namespace RTS.Pages;

public class LoginModel(ILogin login, IActorService actorService, ILogger<LoginModel> logger) : PageModel
{
    [BindProperty]
    public Credentials Input { get; set; } = new();

    [BindProperty(SupportsGet = true)]
    [StringLength(2048)]
    public string? ReturnUrl { get; set; }

    public IActionResult OnGet()
    {
        if (actorService.GetActor() is not null)
            return RedirectToPage("/App/Index");

        return Page();
    }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)
            return Page();

        try
        {
            login.Respond(
                Input.Username.Trim(),
                Input.Password,
                HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                Request.Headers.UserAgent.ToString());

            return Url.IsLocalUrl(ReturnUrl)
                ? LocalRedirect(ReturnUrl!)
                : RedirectToPage("/App/Index");
        }
        catch (Exception exception) when (IsExpectedAuthenticationFailure(exception.Message))
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            return Page();
        }
        catch (Exception exception)
        {
            logger.LogError("Unexpected login failure of type {ExceptionType} for request {RequestId}.",
                exception.GetType().Name, HttpContext.TraceIdentifier);
            ModelState.AddModelError(string.Empty, "در حال حاضر ورود انجام نشد. کمی بعد دوباره تلاش کنید.");
            return Page();
        }
    }

    public sealed class Credentials
    {
        [Required(ErrorMessage = "نام کاربری را وارد کنید."), StringLength(50)]
        [Display(Name = "نام کاربری")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "رمز عبور را وارد کنید."), StringLength(256)]
        [DataType(DataType.Password)]
        [Display(Name = "رمز عبور")]
        public string Password { get; set; } = string.Empty;
    }

    private static bool IsExpectedAuthenticationFailure(string message) => message is
        "حساب کاربری به دلیل تلاش‌های ناموفق زیاد قفل شده است. ۱۵ دقیقه صبر کنید." or
        "نام کاربری یا رمز عبور اشتباه است." or
        "حساب کاربری غیرفعال است.";
}
