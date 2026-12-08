using System;
using System.Text.Json.Serialization;
using AmazonIam.Core.Enum;

namespace AmazonIam.Models.Enums;

/// <summary>
/// State of summary generation. This generation process is asynchronous and this attribute indicates the state of the generation process.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SummaryState>))]
public sealed class SummaryState : OpenStringEnum<SummaryState>
{
    private SummaryState(string value) : base(value)
    {
    }

    public static readonly SummaryState Available = new("AVAILABLE");

    public static readonly SummaryState NotAvailable = new("NOT_AVAILABLE");

    public static readonly SummaryState NotSupported = new("NOT_SUPPORTED");

    public static readonly SummaryState Failed = new("FAILED");

    public TResult Match<TResult>(Func<TResult> onAvailable,
        Func<TResult> onNotAvailable,
        Func<TResult> onNotSupported,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Available => onAvailable(),
            _ when this == NotAvailable => onNotAvailable(),
            _ when this == NotSupported => onNotSupported(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onAvailable,
        Action onNotAvailable,
        Action onNotSupported,
        Action onFailed,
        Action<string> otherwise)
    {
        if (this == Available) onAvailable();
        else if (this == NotAvailable) onNotAvailable();
        else if (this == NotSupported) onNotSupported();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
