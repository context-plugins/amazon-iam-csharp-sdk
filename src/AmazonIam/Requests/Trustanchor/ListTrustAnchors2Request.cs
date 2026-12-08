namespace AmazonIam.Requests.Trustanchor;

/// <summary>
/// The inputs of the ListTrustAnchors2 operation.
/// </summary>
public sealed record ListTrustAnchors2Request
{
    /// <summary>
    /// A token that indicates where the output should continue from, if a previous request did not show all results. To get the next results, make the request again with this value.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The number of resources in the paginated list.
    /// </summary>
    public int? PageSize { get; init; }
}
