using AmazonIam.Models;

namespace AmazonIam.Requests.SamlProvider;

/// <summary>
/// The inputs of the UntagSamlProvider operation.
/// </summary>
public sealed record UntagSamlProviderOperationRequest
{
    public required ActionUntagSamlProviderRequest Body { get; init; }
}
