using System;
using System.Text.Json.Serialization;
using AmazonIam.Core.Enum;

namespace AmazonIam.Models.Enums;

/// <summary>
/// The policy type. For more information about these policy types, see Managed policies and inline policies in the IAM User Guide.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PolicyType>))]
public sealed class PolicyType : OpenStringEnum<PolicyType>
{
    private PolicyType(string value) : base(value)
    {
    }

    public static readonly PolicyType Inline = new("INLINE");

    public static readonly PolicyType Managed = new("MANAGED");

    public TResult Match<TResult>(Func<TResult> onInline, Func<TResult> onManaged, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Inline => onInline(),
            _ when this == Managed => onManaged(),
            _ => otherwise(Value)
        };

    public void Match(Action onInline, Action onManaged, Action<string> otherwise)
    {
        if (this == Inline) onInline();
        else if (this == Managed) onManaged();
        else otherwise(Value);
    }
}
