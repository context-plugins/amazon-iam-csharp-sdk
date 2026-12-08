using System;
using System.Text.Json.Serialization;
using AmazonIam.Core.Enum;

namespace AmazonIam.Models.Enums;

/// <summary>
/// The state of this delegation request. See the Understanding the Request Lifecycle for an explanation of how these states are transitioned.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<State>))]
public sealed class State : OpenStringEnum<State>
{
    private State(string value) : base(value)
    {
    }

    public static readonly State Unassigned = new("UNASSIGNED");

    public static readonly State Assigned = new("ASSIGNED");

    public static readonly State PendingApproval = new("PENDING_APPROVAL");

    public static readonly State Finalized = new("FINALIZED");

    public static readonly State Accepted = new("ACCEPTED");

    public static readonly State Rejected = new("REJECTED");

    public static readonly State Expired = new("EXPIRED");

    public TResult Match<TResult>(Func<TResult> onUnassigned,
        Func<TResult> onAssigned,
        Func<TResult> onPendingApproval,
        Func<TResult> onFinalized,
        Func<TResult> onAccepted,
        Func<TResult> onRejected,
        Func<TResult> onExpired,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Unassigned => onUnassigned(),
            _ when this == Assigned => onAssigned(),
            _ when this == PendingApproval => onPendingApproval(),
            _ when this == Finalized => onFinalized(),
            _ when this == Accepted => onAccepted(),
            _ when this == Rejected => onRejected(),
            _ when this == Expired => onExpired(),
            _ => otherwise(Value)
        };

    public void Match(Action onUnassigned,
        Action onAssigned,
        Action onPendingApproval,
        Action onFinalized,
        Action onAccepted,
        Action onRejected,
        Action onExpired,
        Action<string> otherwise)
    {
        if (this == Unassigned) onUnassigned();
        else if (this == Assigned) onAssigned();
        else if (this == PendingApproval) onPendingApproval();
        else if (this == Finalized) onFinalized();
        else if (this == Accepted) onAccepted();
        else if (this == Rejected) onRejected();
        else if (this == Expired) onExpired();
        else otherwise(Value);
    }
}
