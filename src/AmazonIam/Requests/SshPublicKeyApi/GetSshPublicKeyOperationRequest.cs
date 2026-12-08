using AmazonIam.Models;

namespace AmazonIam.Requests.SshPublicKeyApi;

/// <summary>
/// The inputs of the GetSshPublicKey operation.
/// </summary>
public sealed record GetSshPublicKeyOperationRequest
{
    public required ActionGetSshPublicKeyRequest Body { get; init; }
}
