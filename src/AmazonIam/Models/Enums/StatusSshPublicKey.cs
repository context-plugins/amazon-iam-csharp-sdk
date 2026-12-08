using System;
using System.Text.Json.Serialization;
using AmazonIam.Core.Enum;

namespace AmazonIam.Models.Enums;

/// <summary>
/// The status of the SSH public key. Active means that the key can be used for authentication with an CodeCommit repository. Inactive means that the key cannot be used.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusSshPublicKey>))]
public sealed class StatusSshPublicKey : OpenStringEnum<StatusSshPublicKey>
{
    private StatusSshPublicKey(string value) : base(value)
    {
    }

    public static readonly StatusSshPublicKey Active = new("Active");

    public static readonly StatusSshPublicKey Inactive = new("Inactive");

    public static readonly StatusSshPublicKey Expired = new("Expired");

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
