using System;
using System.Text.Json.Serialization;
using AmazonIam.Core.Enum;

namespace AmazonIam.Models.Enums;

/// <summary>
/// The policy usage method to use for filtering the results. To list only permissions policies, set PolicyUsageFilter to PermissionsPolicy. To list only the policies used to set permissions boundaries, set the value to PermissionsBoundary. This parameter is optional. If it is not included, all policies are returned.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PolicyUsageFilter>))]
public sealed class PolicyUsageFilter : OpenStringEnum<PolicyUsageFilter>
{
    private PolicyUsageFilter(string value) : base(value)
    {
    }

    public static readonly PolicyUsageFilter PermissionsPolicy = new("PermissionsPolicy");

    public static readonly PolicyUsageFilter PermissionsBoundary = new("PermissionsBoundary");

    public TResult Match<TResult>(Func<TResult> onPermissionsPolicy,
        Func<TResult> onPermissionsBoundary,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PermissionsPolicy => onPermissionsPolicy(),
            _ when this == PermissionsBoundary => onPermissionsBoundary(),
            _ => otherwise(Value)
        };

    public void Match(Action onPermissionsPolicy, Action onPermissionsBoundary, Action<string> otherwise)
    {
        if (this == PermissionsPolicy) onPermissionsPolicy();
        else if (this == PermissionsBoundary) onPermissionsBoundary();
        else otherwise(Value);
    }
}
