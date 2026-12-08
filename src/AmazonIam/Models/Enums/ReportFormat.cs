using System;
using System.Text.Json.Serialization;
using AmazonIam.Core.Enum;

namespace AmazonIam.Models.Enums;

/// <summary>
/// The format (MIME type) of the credential report.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ReportFormat>))]
public sealed class ReportFormat : OpenStringEnum<ReportFormat>
{
    private ReportFormat(string value) : base(value)
    {
    }

    public static readonly ReportFormat TextCsv = new("text/csv");

    public TResult Match<TResult>(Func<TResult> onTextCsv, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == TextCsv => onTextCsv(),
            _ => otherwise(Value)
        };

    public void Match(Action onTextCsv, Action<string> otherwise)
    {
        if (this == TextCsv) onTextCsv();
        else otherwise(Value);
    }
}
