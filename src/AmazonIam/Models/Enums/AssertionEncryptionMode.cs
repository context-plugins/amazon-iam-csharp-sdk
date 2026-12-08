using System;
using System.Text.Json.Serialization;
using AmazonIam.Core.Enum;

namespace AmazonIam.Models.Enums;

/// <summary>
/// Specifies the encryption setting for the SAML provider.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AssertionEncryptionMode>))]
public sealed class AssertionEncryptionMode : OpenStringEnum<AssertionEncryptionMode>
{
    private AssertionEncryptionMode(string value) : base(value)
    {
    }

    public static readonly AssertionEncryptionMode Required = new("Required");

    public static readonly AssertionEncryptionMode Allowed = new("Allowed");

    public TResult Match<TResult>(Func<TResult> onRequired, Func<TResult> onAllowed, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Required => onRequired(),
            _ when this == Allowed => onAllowed(),
            _ => otherwise(Value)
        };

    public void Match(Action onRequired, Action onAllowed, Action<string> otherwise)
    {
        if (this == Required) onRequired();
        else if (this == Allowed) onAllowed();
        else otherwise(Value);
    }
}
