using System;
using System.Text.Json.Serialization;
using AmazonIam.Core.Enum;

namespace AmazonIam.Models.Enums;

/// <summary>
/// The status of the service-specific credential. Active means that the key is valid for API calls, while Inactive means it is not.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAwsIdentityAndAccessManagementServiceSpecificCredentialApi>))]
public sealed class StatusAwsIdentityAndAccessManagementServiceSpecificCredentialApi : OpenStringEnum<StatusAwsIdentityAndAccessManagementServiceSpecificCredentialApi>
{
    private StatusAwsIdentityAndAccessManagementServiceSpecificCredentialApi(string value) : base(value)
    {
    }

    public static readonly StatusAwsIdentityAndAccessManagementServiceSpecificCredentialApi Active = new("Active");

    public static readonly StatusAwsIdentityAndAccessManagementServiceSpecificCredentialApi Inactive = new("Inactive");

    public static readonly StatusAwsIdentityAndAccessManagementServiceSpecificCredentialApi Expired = new("Expired");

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
