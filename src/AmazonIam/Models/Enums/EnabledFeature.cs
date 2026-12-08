using System;
using System.Text.Json.Serialization;
using AmazonIam.Core.Enum;

namespace AmazonIam.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<EnabledFeature>))]
public sealed class EnabledFeature : OpenStringEnum<EnabledFeature>
{
    private EnabledFeature(string value) : base(value)
    {
    }

    public static readonly EnabledFeature RootCredentialsManagement = new("RootCredentialsManagement");

    public static readonly EnabledFeature RootSessions = new("RootSessions");

    public TResult Match<TResult>(Func<TResult> onRootCredentialsManagement,
        Func<TResult> onRootSessions,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == RootCredentialsManagement => onRootCredentialsManagement(),
            _ when this == RootSessions => onRootSessions(),
            _ => otherwise(Value)
        };

    public void Match(Action onRootCredentialsManagement, Action onRootSessions, Action<string> otherwise)
    {
        if (this == RootCredentialsManagement) onRootCredentialsManagement();
        else if (this == RootSessions) onRootSessions();
        else otherwise(Value);
    }
}
