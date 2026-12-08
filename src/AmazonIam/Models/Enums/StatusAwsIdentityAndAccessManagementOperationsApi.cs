using System;
using System.Text.Json.Serialization;
using AmazonIam.Core.Enum;

namespace AmazonIam.Models.Enums;

/// <summary>
/// The status of the deletion.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAwsIdentityAndAccessManagementOperationsApi>))]
public sealed class StatusAwsIdentityAndAccessManagementOperationsApi : OpenStringEnum<StatusAwsIdentityAndAccessManagementOperationsApi>
{
    private StatusAwsIdentityAndAccessManagementOperationsApi(string value) : base(value)
    {
    }

    public static readonly StatusAwsIdentityAndAccessManagementOperationsApi Succeeded = new("SUCCEEDED");

    public static readonly StatusAwsIdentityAndAccessManagementOperationsApi InProgress = new("IN_PROGRESS");

    public static readonly StatusAwsIdentityAndAccessManagementOperationsApi Failed = new("FAILED");

    public static readonly StatusAwsIdentityAndAccessManagementOperationsApi NotStarted = new("NOT_STARTED");

    public TResult Match<TResult>(Func<TResult> onSucceeded,
        Func<TResult> onInProgress,
        Func<TResult> onFailed,
        Func<TResult> onNotStarted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Succeeded => onSucceeded(),
            _ when this == InProgress => onInProgress(),
            _ when this == Failed => onFailed(),
            _ when this == NotStarted => onNotStarted(),
            _ => otherwise(Value)
        };

    public void Match(Action onSucceeded,
        Action onInProgress,
        Action onFailed,
        Action onNotStarted,
        Action<string> otherwise)
    {
        if (this == Succeeded) onSucceeded();
        else if (this == InProgress) onInProgress();
        else if (this == Failed) onFailed();
        else if (this == NotStarted) onNotStarted();
        else otherwise(Value);
    }
}
