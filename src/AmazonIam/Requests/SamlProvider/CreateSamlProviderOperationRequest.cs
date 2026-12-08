using AmazonIam.Models;

namespace AmazonIam.Requests.SamlProvider;

/// <summary>
/// The inputs of the CreateSamlProvider operation.
/// </summary>
public sealed record CreateSamlProviderOperationRequest
{
    public required ActionCreateSamlProviderRequest Body { get; init; }
}
