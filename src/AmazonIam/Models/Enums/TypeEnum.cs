using System;
using System.Text.Json.Serialization;
using AmazonIam.Core.Enum;

namespace AmazonIam.Models.Enums;

/// <summary>
/// The data type of the policy parameter value.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeEnum>))]
public sealed class TypeEnum : OpenStringEnum<TypeEnum>
{
    private TypeEnum(string value) : base(value)
    {
    }

    public static readonly TypeEnum String = new("string");

    public static readonly TypeEnum StringList = new("stringList");

    public TResult Match<TResult>(Func<TResult> onString,
        Func<TResult> onStringList,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == String => onString(),
            _ when this == StringList => onStringList(),
            _ => otherwise(Value)
        };

    public void Match(Action onString, Action onStringList, Action<string> otherwise)
    {
        if (this == String) onString();
        else if (this == StringList) onStringList();
        else otherwise(Value);
    }
}
