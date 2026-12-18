namespace Services.Common.Authorization;

public interface ISetRolePermissions
{
    void Respond(Request request);

    public sealed class Request
    {
        public string ApplicationKey { get; set; } = string.Empty;
        public int RoleId { get; set; }
        public IReadOnlyCollection<int> PermissionIds { get; set; } = [];
        public string? PerformedBy { get; set; }
    }
}
