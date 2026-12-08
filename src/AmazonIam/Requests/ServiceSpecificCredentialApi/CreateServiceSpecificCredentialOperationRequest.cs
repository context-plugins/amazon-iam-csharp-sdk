using AmazonIam.Models;

namespace AmazonIam.Requests.ServiceSpecificCredentialApi;

/// <summary>
/// The inputs of the CreateServiceSpecificCredential operation.
/// </summary>
public sealed record CreateServiceSpecificCredentialOperationRequest
{
    public required ActionCreateServiceSpecificCredentialRequest Body { get; init; }
}
