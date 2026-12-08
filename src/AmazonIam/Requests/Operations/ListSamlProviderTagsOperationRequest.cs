using AmazonIam.Models;

namespace AmazonIam.Requests.Operations;

/// <summary>
/// The inputs of the ListSamlProviderTags operation.
/// </summary>
public sealed record ListSamlProviderTagsOperationRequest
{
    public required ActionListSamlProviderTagsRequest Body { get; init; }
}
