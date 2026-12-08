using System;
using System.Text.Json.Serialization;
using AmazonIam.Core.Enum;

namespace AmazonIam.Models.Enums;

/// <summary>
/// Information about the state of the credential report.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateAwsIdentityAndAccessManagementOperationsApi>))]
public sealed class StateAwsIdentityAndAccessManagementOperationsApi : OpenStringEnum<StateAwsIdentityAndAccessManagementOperationsApi>
{
    private StateAwsIdentityAndAccessManagementOperationsApi(string value) : base(value)
    {
    }

    public static readonly StateAwsIdentityAndAccessManagementOperationsApi Started = new("STARTED");

    public static readonly StateAwsIdentityAndAccessManagementOperationsApi Inprogress = new("INPROGRESS");

    public static readonly StateAwsIdentityAndAccessManagementOperationsApi Complete = new("COMPLETE");

    public TResult Match<TResult>(Func<TResult> onStarted,
        Func<TResult> onInprogress,
        Func<TResult> onComplete,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Started => onStarted(),
            _ when this == Inprogress => onInprogress(),
            _ when this == Complete => onComplete(),
            _ => otherwise(Value)
        };

    public void Match(Action onStarted, Action onInprogress, Action onComplete, Action<string> otherwise)
    {
        if (this == Started) onStarted();
        else if (this == Inprogress) onInprogress();
        else if (this == Complete) onComplete();
        else otherwise(Value);
    }
}
