using AmazonIam.Models;

namespace AmazonIam.Requests.SshPublicKeyApi;

/// <summary>
/// The inputs of the UpdateSshPublicKey operation.
/// </summary>
public sealed record UpdateSshPublicKeyOperationRequest
{
    public required ActionUpdateSshPublicKeyRequest Body { get; init; }
}
