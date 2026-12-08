using System;
using System.Text.Json.Serialization;
using AmazonIam.Core.Enum;

namespace AmazonIam.Models.Enums;

/// <summary>
/// The type of job. Service jobs return information about when each service was last accessed. Action jobs also include information about when tracked actions within the service were last accessed.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<JobType>))]
public sealed class JobType : OpenStringEnum<JobType>
{
    private JobType(string value) : base(value)
    {
    }

    public static readonly JobType ServiceLevel = new("SERVICE_LEVEL");

    public static readonly JobType ActionLevel = new("ACTION_LEVEL");

    public TResult Match<TResult>(Func<TResult> onServiceLevel,
        Func<TResult> onActionLevel,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ServiceLevel => onServiceLevel(),
            _ when this == ActionLevel => onActionLevel(),
            _ => otherwise(Value)
        };

    public void Match(Action onServiceLevel, Action onActionLevel, Action<string> otherwise)
    {
        if (this == ServiceLevel) onServiceLevel();
        else if (this == ActionLevel) onActionLevel();
        else otherwise(Value);
    }
}
