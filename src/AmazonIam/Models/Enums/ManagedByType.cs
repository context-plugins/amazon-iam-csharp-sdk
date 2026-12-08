using System;
using System.Text.Json.Serialization;
using AmazonIam.Core.Enum;

namespace AmazonIam.Models.Enums;

/// <summary>
/// Indicates that the role template is managed by an Amazon Web Services service.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ManagedByType>))]
public sealed class ManagedByType : OpenStringEnum<ManagedByType>
{
    private ManagedByType(string value) : base(value)
    {
    }

    public static readonly ManagedByType Service = new("Service");

    public TResult Match<TResult>(Func<TResult> onService, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Service => onService(),
            _ => otherwise(Value)
        };

    public void Match(Action onService, Action<string> otherwise)
    {
        if (this == Service) onService();
        else otherwise(Value);
    }
}
