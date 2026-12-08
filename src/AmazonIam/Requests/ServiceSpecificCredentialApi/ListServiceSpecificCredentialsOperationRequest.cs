using AmazonIam.Models;

namespace AmazonIam.Requests.ServiceSpecificCredentialApi;

/// <summary>
/// The inputs of the ListServiceSpecificCredentials operation.
/// </summary>
public sealed record ListServiceSpecificCredentialsOperationRequest
{
    public required ActionListServiceSpecificCredentialsRequest Body { get; init; }
}
