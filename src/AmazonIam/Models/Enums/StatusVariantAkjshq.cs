using System;
using System.Text.Json.Serialization;
using AmazonIam.Core.Enum;

namespace AmazonIam.Models.Enums;

/// <summary>
/// The status you want to assign to the secret access key. Active means that the key can be used for programmatic calls to Amazon Web Services, while Inactive means that the key cannot be used.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusVariantAkjshq>))]
public sealed class StatusVariantAkjshq : OpenStringEnum<StatusVariantAkjshq>
{
    private StatusVariantAkjshq(string value) : base(value)
    {
    }

    public static readonly StatusVariantAkjshq Active = new("Active");

    public static readonly StatusVariantAkjshq Inactive = new("Inactive");

    public static readonly StatusVariantAkjshq Expired = new("Expired");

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
