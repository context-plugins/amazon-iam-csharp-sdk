using AmazonIam.Models;

namespace AmazonIam.Requests.SamlProvider;

/// <summary>
/// The inputs of the ListSamlProviders operation.
/// </summary>
public sealed record ListSamlProvidersRequest
{
    public required ActionListSamlProvidersRequest Body { get; init; }
}
