using AmazonIam.Models;

namespace AmazonIam.Requests.ServiceSpecificCredentialApi;

/// <summary>
/// The inputs of the UpdateServiceSpecificCredential operation.
/// </summary>
public sealed record UpdateServiceSpecificCredentialOperationRequest
{
    public required ActionUpdateServiceSpecificCredentialRequest Body { get; init; }
}
