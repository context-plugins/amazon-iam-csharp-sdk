using System;
using System.Text.Json.Serialization;
using AmazonIam.Core.Enum;

namespace AmazonIam.Models.Enums;

/// <summary>
/// The status of the access key. Active means that the key is valid for API calls; Inactive means it is not.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAccessKeyMetadata>))]
public sealed class StatusAccessKeyMetadata : OpenStringEnum<StatusAccessKeyMetadata>
{
    private StatusAccessKeyMetadata(string value) : base(value)
    {
    }

    public static readonly StatusAccessKeyMetadata Active = new("Active");

    public static readonly StatusAccessKeyMetadata Inactive = new("Inactive");

    public static readonly StatusAccessKeyMetadata Expired = new("Expired");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onInactive,
        Func<TResult> onExpired,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Inactive => onInactive(),
            _ when this == Expired => onExpired(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onInactive, Action onExpired, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Inactive) onInactive();
        else if (this == Expired) onExpired();
        else otherwise(Value);
    }
}
