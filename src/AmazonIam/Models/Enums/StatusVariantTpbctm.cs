using System;
using System.Text.Json.Serialization;
using AmazonIam.Core.Enum;

namespace AmazonIam.Models.Enums;

/// <summary>
/// The status you want to assign to the certificate. Active means that the certificate can be used for programmatic calls to Amazon Web Services Inactive means that the certificate cannot be used.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusVariantTpbctm>))]
public sealed class StatusVariantTpbctm : OpenStringEnum<StatusVariantTpbctm>
{
    private StatusVariantTpbctm(string value) : base(value)
    {
    }

    public static readonly StatusVariantTpbctm Active = new("Active");

    public static readonly StatusVariantTpbctm Inactive = new("Inactive");

    public static readonly StatusVariantTpbctm Expired = new("Expired");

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
