using System;
using System.Text.Json.Serialization;
using AmazonIam.Core.Enum;

namespace AmazonIam.Models.Enums;

/// <summary>
/// The type of entity (user or role) that used the policy to access the service to which the inline policy is attached. This field is null for managed policies. For more information about these policy types, see Managed policies and inline policies in the IAM User Guide.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EntityType>))]
public sealed class EntityType : OpenStringEnum<EntityType>
{
    private EntityType(string value) : base(value)
    {
    }

    public static readonly EntityType User = new("USER");

    public static readonly EntityType Role = new("ROLE");

    public static readonly EntityType Group = new("GROUP");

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
