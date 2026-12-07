namespace FormaOS.Common.Presentation.UI.Authorization;

internal static class PolicyNameHelper
{
    public const string Prefix = "Permissions";

    public static bool IsValidPolicyName(string? policyName) =>
        policyName != null && policyName.Contains(':', StringComparison.OrdinalIgnoreCase);

    public static string GeneratePolicyNameFor(string permissions) =>
        $"{permissions}";

    public static string GetPermissionsFrom(string policyName)
    {
        string permissionsValue = policyName;

        return permissionsValue;
    }
}
