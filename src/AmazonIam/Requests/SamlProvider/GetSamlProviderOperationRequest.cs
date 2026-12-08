using AmazonIam.Models;

namespace AmazonIam.Requests.SamlProvider;

/// <summary>
/// The inputs of the GetSamlProvider operation.
/// </summary>
public sealed record GetSamlProviderOperationRequest
{
    public required ActionGetSamlProviderRequest Body { get; init; }
}
