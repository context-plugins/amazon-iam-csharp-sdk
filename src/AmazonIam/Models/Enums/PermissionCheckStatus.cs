using System;
using System.Text.Json.Serialization;
using AmazonIam.Core.Enum;

namespace AmazonIam.Models.Enums;

/// <summary>
/// The status of the permission check for the delegation request. This value indicates the status of the process to check whether the caller has sufficient permissions to cover the requested actions in the delegation request. Since this is an asynchronous process, there are three potential values: IN_PROGRESS : The permission check process has started. COMPLETED : The permission check process has completed. The PermissionCheckResult will include the result. FAILED : The permission check process has failed.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PermissionCheckStatus>))]
public sealed class PermissionCheckStatus : OpenStringEnum<PermissionCheckStatus>
{
    private PermissionCheckStatus(string value) : base(value)
    {
    }

    public static readonly PermissionCheckStatus Complete = new("COMPLETE");

    public static readonly PermissionCheckStatus InProgress = new("IN_PROGRESS");

    public static readonly PermissionCheckStatus Failed = new("FAILED");

    public TResult Match<TResult>(Func<TResult> onComplete,
        Func<TResult> onInProgress,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Complete => onComplete(),
            _ when this == InProgress => onInProgress(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onComplete, Action onInProgress, Action onFailed, Action<string> otherwise)
    {
        if (this == Complete) onComplete();
        else if (this == InProgress) onInProgress();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
