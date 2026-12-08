using System;
using System.Text.Json.Serialization;
using AmazonIam.Core.Enum;

namespace AmazonIam.Models.Enums;

/// <summary>
/// The type of entity (user or role).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeAwsIdentityAndAccessManagementServiceLastAccessedDetailApi>))]
public sealed class TypeAwsIdentityAndAccessManagementServiceLastAccessedDetailApi : OpenStringEnum<TypeAwsIdentityAndAccessManagementServiceLastAccessedDetailApi>
{
    private TypeAwsIdentityAndAccessManagementServiceLastAccessedDetailApi(string value) : base(value)
    {
    }

    public static readonly TypeAwsIdentityAndAccessManagementServiceLastAccessedDetailApi User = new("USER");

    public static readonly TypeAwsIdentityAndAccessManagementServiceLastAccessedDetailApi Role = new("ROLE");

    public static readonly TypeAwsIdentityAndAccessManagementServiceLastAccessedDetailApi Group = new("GROUP");

    public TResult Match<TResult>(Func<TResult> onUser,
        Func<TResult> onRole,
        Func<TResult> onGroup,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == User => onUser(),
            _ when this == Role => onRole(),
            _ when this == Group => onGroup(),
            _ => otherwise(Value)
        };

    public void Match(Action onUser, Action onRole, Action onGroup, Action<string> otherwise)
    {
        if (this == User) onUser();
        else if (this == Role) onRole();
        else if (this == Group) onGroup();
        else otherwise(Value);
    }
}
