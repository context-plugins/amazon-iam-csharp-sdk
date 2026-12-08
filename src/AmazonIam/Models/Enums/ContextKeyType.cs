using System;
using System.Text.Json.Serialization;
using AmazonIam.Core.Enum;

namespace AmazonIam.Models.Enums;

/// <summary>
/// The data type of the value (or values) specified in the ContextKeyValues parameter.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ContextKeyType>))]
public sealed class ContextKeyType : OpenStringEnum<ContextKeyType>
{
    private ContextKeyType(string value) : base(value)
    {
    }

    public static readonly ContextKeyType String = new("string");

    public static readonly ContextKeyType StringList = new("stringList");

    public static readonly ContextKeyType Numeric = new("numeric");

    public static readonly ContextKeyType NumericList = new("numericList");

    public static readonly ContextKeyType Boolean = new("boolean");

    public static readonly ContextKeyType BooleanList = new("booleanList");

    public static readonly ContextKeyType Ip = new("ip");

    public static readonly ContextKeyType IpList = new("ipList");

    public static readonly ContextKeyType Binary = new("binary");

    public static readonly ContextKeyType BinaryList = new("binaryList");

    public static readonly ContextKeyType Date = new("date");

    public static readonly ContextKeyType DateList = new("dateList");

    public TResult Match<TResult>(Func<TResult> onString,
        Func<TResult> onStringList,
        Func<TResult> onNumeric,
        Func<TResult> onNumericList,
        Func<TResult> onBoolean,
        Func<TResult> onBooleanList,
        Func<TResult> onIp,
        Func<TResult> onIpList,
        Func<TResult> onBinary,
        Func<TResult> onBinaryList,
        Func<TResult> onDate,
        Func<TResult> onDateList,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == String => onString(),
            _ when this == StringList => onStringList(),
            _ when this == Numeric => onNumeric(),
            _ when this == NumericList => onNumericList(),
            _ when this == Boolean => onBoolean(),
            _ when this == BooleanList => onBooleanList(),
            _ when this == Ip => onIp(),
            _ when this == IpList => onIpList(),
            _ when this == Binary => onBinary(),
            _ when this == BinaryList => onBinaryList(),
            _ when this == Date => onDate(),
            _ when this == DateList => onDateList(),
            _ => otherwise(Value)
        };

    public void Match(Action onString,
        Action onStringList,
        Action onNumeric,
        Action onNumericList,
        Action onBoolean,
        Action onBooleanList,
        Action onIp,
        Action onIpList,
        Action onBinary,
        Action onBinaryList,
        Action onDate,
        Action onDateList,
        Action<string> otherwise)
    {
        if (this == String) onString();
        else if (this == StringList) onStringList();
        else if (this == Numeric) onNumeric();
        else if (this == NumericList) onNumericList();
        else if (this == Boolean) onBoolean();
        else if (this == BooleanList) onBooleanList();
        else if (this == Ip) onIp();
        else if (this == IpList) onIpList();
        else if (this == Binary) onBinary();
        else if (this == BinaryList) onBinaryList();
        else if (this == Date) onDate();
        else if (this == DateList) onDateList();
        else otherwise(Value);
    }
}
