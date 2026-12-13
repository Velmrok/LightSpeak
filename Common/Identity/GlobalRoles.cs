namespace Common.Identity;

public static class GlobalRoles
{
    public const string Admin = "admin";

    public static readonly IReadOnlySet<string> All = new HashSet<string> { Admin };
}
