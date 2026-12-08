using System;
using System.Text.Json.Serialization;
using AmazonIam.Core.Enum;

namespace AmazonIam.Models.Enums;

/// <summary>
/// The permissions boundary usage type that indicates what type of IAM resource is used as the permissions boundary for an entity. This data type can only have a value of Policy.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PermissionsBoundaryType>))]
public sealed class PermissionsBoundaryType : OpenStringEnum<PermissionsBoundaryType>
{
    private PermissionsBoundaryType(string value) : base(value)
    {
    }

    public static readonly PermissionsBoundaryType PermissionsBoundaryPolicy = new("PermissionsBoundaryPolicy");

    public TResult Match<TResult>(Func<TResult> onPermissionsBoundaryPolicy, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PermissionsBoundaryPolicy => onPermissionsBoundaryPolicy(),
            _ => otherwise(Value)
        };

    public void Match(Action onPermissionsBoundaryPolicy, Action<string> otherwise)
    {
        if (this == PermissionsBoundaryPolicy) onPermissionsBoundaryPolicy();
        else otherwise(Value);
    }
}
