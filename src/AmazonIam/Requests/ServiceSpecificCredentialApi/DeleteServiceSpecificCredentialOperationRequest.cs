using AmazonIam.Models;

namespace AmazonIam.Requests.ServiceSpecificCredentialApi;

/// <summary>
/// The inputs of the DeleteServiceSpecificCredential operation.
/// </summary>
public sealed record DeleteServiceSpecificCredentialOperationRequest
{
    public required ActionDeleteServiceSpecificCredentialRequest Body { get; init; }
}
