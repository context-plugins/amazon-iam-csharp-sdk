using AmazonIam.Models;

namespace AmazonIam.Requests.SamlProvider;

/// <summary>
/// The inputs of the UpdateSamlProvider operation.
/// </summary>
public sealed record UpdateSamlProviderOperationRequest
{
    public required ActionUpdateSamlProviderRequest Body { get; init; }
}
