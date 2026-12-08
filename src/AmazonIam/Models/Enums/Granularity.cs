using System;
using System.Text.Json.Serialization;
using AmazonIam.Core.Enum;

namespace AmazonIam.Models.Enums;

/// <summary>
/// The level of detail that you want to generate. You can specify whether you want to generate information about the last attempt to access services or actions. If you specify service-level granularity, this operation generates only service data. If you specify action-level granularity, it generates service and action data. If you don't include this optional parameter, the operation generates service data.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Granularity>))]
public sealed class Granularity : OpenStringEnum<Granularity>
{
    private Granularity(string value) : base(value)
    {
    }

    public static readonly Granularity ServiceLevel = new("SERVICE_LEVEL");

    public static readonly Granularity ActionLevel = new("ACTION_LEVEL");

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
