using System;
using System.Text.Json.Serialization;
using AmazonIam.Core.Enum;

namespace AmazonIam.Models.Enums;

/// <summary>
/// The entity type to use for filtering the results. For example, when EntityFilter is Role, only the roles that are attached to the specified policy are returned. This parameter is optional. If it is not included, all attached entities (users, groups, and roles) are returned. The argument for this parameter must be one of the valid values listed below.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EntityFilter>))]
public sealed class EntityFilter : OpenStringEnum<EntityFilter>
{
    private EntityFilter(string value) : base(value)
    {
    }

    public static readonly EntityFilter User = new("User");

    public static readonly EntityFilter Role = new("Role");

    public static readonly EntityFilter Group = new("Group");

    public static readonly EntityFilter LocalManagedPolicy = new("LocalManagedPolicy");

    public static readonly EntityFilter AwsManagedPolicy = new("AWSManagedPolicy");

    public TResult Match<TResult>(Func<TResult> onUser,
        Func<TResult> onRole,
        Func<TResult> onGroup,
        Func<TResult> onLocalManagedPolicy,
        Func<TResult> onAwsManagedPolicy,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == User => onUser(),
            _ when this == Role => onRole(),
            _ when this == Group => onGroup(),
            _ when this == LocalManagedPolicy => onLocalManagedPolicy(),
            _ when this == AwsManagedPolicy => onAwsManagedPolicy(),
            _ => otherwise(Value)
        };

    public void Match(Action onUser,
        Action onRole,
        Action onGroup,
        Action onLocalManagedPolicy,
        Action onAwsManagedPolicy,
        Action<string> otherwise)
    {
        if (this == User) onUser();
        else if (this == Role) onRole();
        else if (this == Group) onGroup();
        else if (this == LocalManagedPolicy) onLocalManagedPolicy();
        else if (this == AwsManagedPolicy) onAwsManagedPolicy();
        else otherwise(Value);
    }
}
