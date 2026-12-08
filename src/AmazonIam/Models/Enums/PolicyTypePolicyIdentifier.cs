using System;
using System.Text.Json.Serialization;
using AmazonIam.Core.Enum;

namespace AmazonIam.Models.Enums;

/// <summary>
/// The policy type to identify. All policies of the specified type are matched.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PolicyTypePolicyIdentifier>))]
public sealed class PolicyTypePolicyIdentifier : OpenStringEnum<PolicyTypePolicyIdentifier>
{
    private PolicyTypePolicyIdentifier(string value) : base(value)
    {
    }

    public static readonly PolicyTypePolicyIdentifier Inline = new("inline");

    public static readonly PolicyTypePolicyIdentifier AwsManaged = new("aws-managed");

    public static readonly PolicyTypePolicyIdentifier UserManaged = new("user-managed");

    public static readonly PolicyTypePolicyIdentifier PermissionBoundary = new("permission-boundary");

    public static readonly PolicyTypePolicyIdentifier Scp = new("scp");

    public static readonly PolicyTypePolicyIdentifier Rcp = new("rcp");

    public TResult Match<TResult>(Func<TResult> onInline,
        Func<TResult> onAwsManaged,
        Func<TResult> onUserManaged,
        Func<TResult> onPermissionBoundary,
        Func<TResult> onScp,
        Func<TResult> onRcp,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Inline => onInline(),
            _ when this == AwsManaged => onAwsManaged(),
            _ when this == UserManaged => onUserManaged(),
            _ when this == PermissionBoundary => onPermissionBoundary(),
            _ when this == Scp => onScp(),
            _ when this == Rcp => onRcp(),
            _ => otherwise(Value)
        };

    public void Match(Action onInline,
        Action onAwsManaged,
        Action onUserManaged,
        Action onPermissionBoundary,
        Action onScp,
        Action onRcp,
        Action<string> otherwise)
    {
        if (this == Inline) onInline();
        else if (this == AwsManaged) onAwsManaged();
        else if (this == UserManaged) onUserManaged();
        else if (this == PermissionBoundary) onPermissionBoundary();
        else if (this == Scp) onScp();
        else if (this == Rcp) onRcp();
        else otherwise(Value);
    }
}
