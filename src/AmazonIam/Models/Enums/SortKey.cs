using System;
using System.Text.Json.Serialization;
using AmazonIam.Core.Enum;

namespace AmazonIam.Models.Enums;

/// <summary>
/// The key that is used to sort the results. If you choose the namespace key, the results are returned in alphabetical order. If you choose the time key, the results are sorted numerically by the date and time.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SortKey>))]
public sealed class SortKey : OpenStringEnum<SortKey>
{
    private SortKey(string value) : base(value)
    {
    }

    public static readonly SortKey ServiceNamespaceAscending = new("SERVICE_NAMESPACE_ASCENDING");

    public static readonly SortKey ServiceNamespaceDescending = new("SERVICE_NAMESPACE_DESCENDING");

    public static readonly SortKey LastAuthenticatedTimeAscending = new("LAST_AUTHENTICATED_TIME_ASCENDING");

    public static readonly SortKey LastAuthenticatedTimeDescending = new("LAST_AUTHENTICATED_TIME_DESCENDING");

    public TResult Match<TResult>(Func<TResult> onServiceNamespaceAscending,
        Func<TResult> onServiceNamespaceDescending,
        Func<TResult> onLastAuthenticatedTimeAscending,
        Func<TResult> onLastAuthenticatedTimeDescending,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ServiceNamespaceAscending => onServiceNamespaceAscending(),
            _ when this == ServiceNamespaceDescending => onServiceNamespaceDescending(),
            _ when this == LastAuthenticatedTimeAscending => onLastAuthenticatedTimeAscending(),
            _ when this == LastAuthenticatedTimeDescending => onLastAuthenticatedTimeDescending(),
            _ => otherwise(Value)
        };

    public void Match(Action onServiceNamespaceAscending,
        Action onServiceNamespaceDescending,
        Action onLastAuthenticatedTimeAscending,
        Action onLastAuthenticatedTimeDescending,
        Action<string> otherwise)
    {
        if (this == ServiceNamespaceAscending) onServiceNamespaceAscending();
        else if (this == ServiceNamespaceDescending) onServiceNamespaceDescending();
        else if (this == LastAuthenticatedTimeAscending) onLastAuthenticatedTimeAscending();
        else if (this == LastAuthenticatedTimeDescending) onLastAuthenticatedTimeDescending();
        else otherwise(Value);
    }
}
