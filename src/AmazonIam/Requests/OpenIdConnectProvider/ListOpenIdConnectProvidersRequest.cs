using AmazonIam.Models;

namespace AmazonIam.Requests.OpenIdConnectProvider;

/// <summary>
/// The inputs of the ListOpenIdConnectProviders operation.
/// </summary>
public sealed record ListOpenIdConnectProvidersRequest
{
    public required ActionListOpenIdConnectProvidersRequest Body { get; init; }
}
