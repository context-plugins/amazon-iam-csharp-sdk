using System;
using System.Text.Json.Serialization;
using AmazonIam.Core.Enum;

namespace AmazonIam.Models.Enums;

/// <summary>
/// Specifies the public key encoding format to use in the response. To retrieve the public key in ssh-rsa format, use SSH. To retrieve the public key in PEM format, use PEM.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Encoding>))]
public sealed class Encoding : OpenStringEnum<Encoding>
{
    private Encoding(string value) : base(value)
    {
    }

    public static readonly Encoding Ssh = new("SSH");

    public static readonly Encoding Pem = new("PEM");

    public TResult Match<TResult>(Func<TResult> onSsh, Func<TResult> onPem, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ssh => onSsh(),
            _ when this == Pem => onPem(),
            _ => otherwise(Value)
        };

    public void Match(Action onSsh, Action onPem, Action<string> otherwise)
    {
        if (this == Ssh) onSsh();
        else if (this == Pem) onPem();
        else otherwise(Value);
    }
}
