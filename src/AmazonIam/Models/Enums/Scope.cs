using System;
using System.Text.Json.Serialization;
using AmazonIam.Core.Enum;

namespace AmazonIam.Models.Enums;

/// <summary>
/// The scope to use for filtering the results. To list only Amazon Web Services managed policies, set Scope to AWS. To list only the customer managed policies in your Amazon Web Services account, set Scope to Local. This parameter is optional. If it is not included, or if it is set to All, all policies are returned.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Scope>))]
public sealed class Scope : OpenStringEnum<Scope>
{
    private Scope(string value) : base(value)
    {
    }

    public static readonly Scope All = new("All");

    public static readonly Scope Aws = new("AWS");

    public static readonly Scope Local = new("Local");

    public TResult Match<TResult>(Func<TResult> onAll,
        Func<TResult> onAws,
        Func<TResult> onLocal,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == All => onAll(),
            _ when this == Aws => onAws(),
            _ when this == Local => onLocal(),
            _ => otherwise(Value)
        };

    public void Match(Action onAll, Action onAws, Action onLocal, Action<string> otherwise)
    {
        if (this == All) onAll();
        else if (this == Aws) onAws();
        else if (this == Local) onLocal();
        else otherwise(Value);
    }
}
