using System;
using System.Text.Json.Serialization;
using AmazonIam.Core.Enum;

namespace AmazonIam.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Filter>))]
public sealed class Filter : OpenStringEnum<Filter>
{
    private Filter(string value) : base(value)
    {
    }

    public static readonly Filter User = new("User");

    public static readonly Filter Role = new("Role");

    public static readonly Filter Group = new("Group");

    public static readonly Filter LocalManagedPolicy = new("LocalManagedPolicy");

    public static readonly Filter AwsManagedPolicy = new("AWSManagedPolicy");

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
