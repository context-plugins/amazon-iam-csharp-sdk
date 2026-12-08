using System;
using System.Text.Json.Serialization;
using AmazonIam.Core.Enum;

namespace AmazonIam.Models.Enums;

/// <summary>
/// The data type of the parameter. Valid values are String, StringList, Number, NumberList, Arn, and ArnList.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeAwsIdentityAndAccessManagementOperationsApi>))]
public sealed class TypeAwsIdentityAndAccessManagementOperationsApi : OpenStringEnum<TypeAwsIdentityAndAccessManagementOperationsApi>
{
    private TypeAwsIdentityAndAccessManagementOperationsApi(string value) : base(value)
    {
    }

    public static readonly TypeAwsIdentityAndAccessManagementOperationsApi String = new("String");

    public static readonly TypeAwsIdentityAndAccessManagementOperationsApi StringList = new("StringList");

    public static readonly TypeAwsIdentityAndAccessManagementOperationsApi Number = new("Number");

    public static readonly TypeAwsIdentityAndAccessManagementOperationsApi NumberList = new("NumberList");

    public static readonly TypeAwsIdentityAndAccessManagementOperationsApi Arn = new("Arn");

    public static readonly TypeAwsIdentityAndAccessManagementOperationsApi ArnList = new("ArnList");

    public TResult Match<TResult>(Func<TResult> onString,
        Func<TResult> onStringList,
        Func<TResult> onNumber,
        Func<TResult> onNumberList,
        Func<TResult> onArn,
        Func<TResult> onArnList,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == String => onString(),
            _ when this == StringList => onStringList(),
            _ when this == Number => onNumber(),
            _ when this == NumberList => onNumberList(),
            _ when this == Arn => onArn(),
            _ when this == ArnList => onArnList(),
            _ => otherwise(Value)
        };

    public void Match(Action onString,
        Action onStringList,
        Action onNumber,
        Action onNumberList,
        Action onArn,
        Action onArnList,
        Action<string> otherwise)
    {
        if (this == String) onString();
        else if (this == StringList) onStringList();
        else if (this == Number) onNumber();
        else if (this == NumberList) onNumberList();
        else if (this == Arn) onArn();
        else if (this == ArnList) onArnList();
        else otherwise(Value);
    }
}
