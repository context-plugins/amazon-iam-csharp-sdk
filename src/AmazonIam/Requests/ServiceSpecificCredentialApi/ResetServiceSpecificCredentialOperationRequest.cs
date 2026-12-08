using AmazonIam.Models;

namespace AmazonIam.Requests.ServiceSpecificCredentialApi;

/// <summary>
/// The inputs of the ResetServiceSpecificCredential operation.
/// </summary>
public sealed record ResetServiceSpecificCredentialOperationRequest
{
    public required ActionResetServiceSpecificCredentialRequest Body { get; init; }
}
