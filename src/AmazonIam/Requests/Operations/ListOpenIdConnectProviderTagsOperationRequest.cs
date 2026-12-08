using AmazonIam.Models;

namespace AmazonIam.Requests.Operations;

/// <summary>
/// The inputs of the ListOpenIdConnectProviderTags operation.
/// </summary>
public sealed record ListOpenIdConnectProviderTagsOperationRequest
{
    public required ActionListOpenIdConnectProviderTagsRequest Body { get; init; }
}
