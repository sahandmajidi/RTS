namespace RTS.Pages.App;

public class ContentModel : RtsPermissionPageModel
{
    protected override string RequiredPermission => "rts.content.manage";
    public void OnGet()
    {
    }
}
