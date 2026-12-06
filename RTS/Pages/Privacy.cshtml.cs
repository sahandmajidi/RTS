using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace RTS.Pages;

public class PrivacyModel : PageModel
{
    public void OnGet()
    {
        ViewData["Title"] = "حریم خصوصی";
        ViewData["SeoTitle"] = "حریم خصوصی و استفاده از اطلاعات | جمال رحیمی‌پور";
        ViewData["MetaDescription"] = "توضیح درباره اطلاعاتی که در فرم‌های ارزیابی و درخواست همکاری ثبت می‌شوند و نحوه استفاده و دسترسی به آن‌ها.";
        ViewData["CanonicalUrl"] = "https://jamalrahimi.com/privacy";
        ViewData["SkipTarget"] = "privacy-content";
    }
}
