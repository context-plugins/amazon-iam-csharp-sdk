using System;
using System.Text.Json.Serialization;
using AmazonIam.Core.Enum;

namespace AmazonIam.Models.Enums;

/// <summary>
/// The status (Unassigned or Assigned) of the devices to list. If you do not specify an AssignmentStatus, the operation defaults to Any, which lists both assigned and unassigned virtual MFA devices.,
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AssignmentStatus>))]
public sealed class AssignmentStatus : OpenStringEnum<AssignmentStatus>
{
    private AssignmentStatus(string value) : base(value)
    {
    }

    public static readonly AssignmentStatus Assigned = new("Assigned");

    public static readonly AssignmentStatus Unassigned = new("Unassigned");

    public static readonly AssignmentStatus Any = new("Any");

    public TResult Match<TResult>(Func<TResult> onAssigned,
        Func<TResult> onUnassigned,
        Func<TResult> onAny,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Assigned => onAssigned(),
            _ when this == Unassigned => onUnassigned(),
            _ when this == Any => onAny(),
            _ => otherwise(Value)
        };

    public void Match(Action onAssigned, Action onUnassigned, Action onAny, Action<string> otherwise)
    {
        if (this == Assigned) onAssigned();
        else if (this == Unassigned) onUnassigned();
        else if (this == Any) onAny();
        else otherwise(Value);
    }
}
