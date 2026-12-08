using AmazonIam.Models;

namespace AmazonIam.Requests.SamlProvider;

/// <summary>
/// The inputs of the DeleteSamlProvider operation.
/// </summary>
public sealed record DeleteSamlProviderOperationRequest
{
    public required ActionDeleteSamlProviderRequest Body { get; init; }
}
