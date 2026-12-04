using Web.Common;

namespace RTS.Pages.App;

public abstract class RtsPermissionPageModel : PermissionPageModel
{
    protected override string PermissionApplicationKey => "rts";
}
