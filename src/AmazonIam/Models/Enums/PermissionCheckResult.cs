using System;
using System.Text.Json.Serialization;
using AmazonIam.Core.Enum;

namespace AmazonIam.Models.Enums;

/// <summary>
/// The result of the permission check, indicating whether the caller has sufficient permissions to cover the requested permissions. This is an approximate result. ALLOWED : The caller has sufficient permissions cover all the requested permissions. DENIED : The caller does not have sufficient permissions to cover all the requested permissions. UNSURE : It is not possible to determine whether the caller has all the permissions needed. This output is most likely for cases when the caller has permissions with conditions.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PermissionCheckResult>))]
public sealed class PermissionCheckResult : OpenStringEnum<PermissionCheckResult>
{
    private PermissionCheckResult(string value) : base(value)
    {
    }

    public static readonly PermissionCheckResult Allowed = new("ALLOWED");

    public static readonly PermissionCheckResult Denied = new("DENIED");

    public static readonly PermissionCheckResult Unsure = new("UNSURE");

    public TResult Match<TResult>(Func<TResult> onAllowed,
        Func<TResult> onDenied,
        Func<TResult> onUnsure,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Allowed => onAllowed(),
            _ when this == Denied => onDenied(),
            _ when this == Unsure => onUnsure(),
            _ => otherwise(Value)
        };

    public void Match(Action onAllowed, Action onDenied, Action onUnsure, Action<string> otherwise)
    {
        if (this == Allowed) onAllowed();
        else if (this == Denied) onDenied();
        else if (this == Unsure) onUnsure();
        else otherwise(Value);
    }
}
