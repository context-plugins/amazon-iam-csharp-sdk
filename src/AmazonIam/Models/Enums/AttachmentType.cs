using System;
using System.Text.Json.Serialization;
using AmazonIam.Core.Enum;

namespace AmazonIam.Models.Enums;

/// <summary>
/// The type of IAM entity that the inline policy is attached to.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AttachmentType>))]
public sealed class AttachmentType : OpenStringEnum<AttachmentType>
{
    private AttachmentType(string value) : base(value)
    {
    }

    public static readonly AttachmentType User = new("user");

    public static readonly AttachmentType Group = new("group");

    public static readonly AttachmentType Role = new("role");

    public TResult Match<TResult>(Func<TResult> onUser,
        Func<TResult> onGroup,
        Func<TResult> onRole,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == User => onUser(),
            _ when this == Group => onGroup(),
            _ when this == Role => onRole(),
            _ => otherwise(Value)
        };

    public void Match(Action onUser, Action onGroup, Action onRole, Action<string> otherwise)
    {
        if (this == User) onUser();
        else if (this == Group) onGroup();
        else if (this == Role) onRole();
        else otherwise(Value);
    }
}
