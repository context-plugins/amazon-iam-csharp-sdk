using System;
using System.Text.Json.Serialization;
using AmazonIam.Core.Enum;

namespace AmazonIam.Models.Enums;

/// <summary>
/// The result of the simulation of the simulated API operation on the resource specified in EvalResourceName.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EvalResourceDecision>))]
public sealed class EvalResourceDecision : OpenStringEnum<EvalResourceDecision>
{
    private EvalResourceDecision(string value) : base(value)
    {
    }

    public static readonly EvalResourceDecision Allowed = new("allowed");

    public static readonly EvalResourceDecision ExplicitDeny = new("explicitDeny");

    public static readonly EvalResourceDecision ImplicitDeny = new("implicitDeny");

    public TResult Match<TResult>(Func<TResult> onAllowed,
        Func<TResult> onExplicitDeny,
        Func<TResult> onImplicitDeny,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Allowed => onAllowed(),
            _ when this == ExplicitDeny => onExplicitDeny(),
            _ when this == ImplicitDeny => onImplicitDeny(),
            _ => otherwise(Value)
        };

    public void Match(Action onAllowed, Action onExplicitDeny, Action onImplicitDeny, Action<string> otherwise)
    {
        if (this == Allowed) onAllowed();
        else if (this == ExplicitDeny) onExplicitDeny();
        else if (this == ImplicitDeny) onImplicitDeny();
        else otherwise(Value);
    }
}
