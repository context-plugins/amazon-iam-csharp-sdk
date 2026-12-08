using System;
using System.Text.Json.Serialization;
using AmazonIam.Core.Enum;

namespace AmazonIam.Models.Enums;

/// <summary>
/// The type of the policy.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SourcePolicyType>))]
public sealed class SourcePolicyType : OpenStringEnum<SourcePolicyType>
{
    private SourcePolicyType(string value) : base(value)
    {
    }

    public static readonly SourcePolicyType User = new("user");

    public static readonly SourcePolicyType Group = new("group");

    public static readonly SourcePolicyType Role = new("role");

    public static readonly SourcePolicyType AwsManaged = new("aws-managed");

    public static readonly SourcePolicyType UserManaged = new("user-managed");

    public static readonly SourcePolicyType Resource = new("resource");

    public static readonly SourcePolicyType None = new("none");

    public TResult Match<TResult>(Func<TResult> onUser,
        Func<TResult> onGroup,
        Func<TResult> onRole,
        Func<TResult> onAwsManaged,
        Func<TResult> onUserManaged,
        Func<TResult> onResource,
        Func<TResult> onNone,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == User => onUser(),
            _ when this == Group => onGroup(),
            _ when this == Role => onRole(),
            _ when this == AwsManaged => onAwsManaged(),
            _ when this == UserManaged => onUserManaged(),
            _ when this == Resource => onResource(),
            _ when this == None => onNone(),
            _ => otherwise(Value)
        };

    public void Match(Action onUser,
        Action onGroup,
        Action onRole,
        Action onAwsManaged,
        Action onUserManaged,
        Action onResource,
        Action onNone,
        Action<string> otherwise)
    {
        if (this == User) onUser();
        else if (this == Group) onGroup();
        else if (this == Role) onRole();
        else if (this == AwsManaged) onAwsManaged();
        else if (this == UserManaged) onUserManaged();
        else if (this == Resource) onResource();
        else if (this == None) onNone();
        else otherwise(Value);
    }
}
