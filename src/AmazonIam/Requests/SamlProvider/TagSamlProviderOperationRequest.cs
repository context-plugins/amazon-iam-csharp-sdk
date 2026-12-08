using AmazonIam.Models;

namespace AmazonIam.Requests.SamlProvider;

/// <summary>
/// The inputs of the TagSamlProvider operation.
/// </summary>
public sealed record TagSamlProviderOperationRequest
{
    public required ActionTagSamlProviderRequest Body { get; init; }
}
