using AmazonIam.Models;

namespace AmazonIam.Requests.SshPublicKeyApi;

/// <summary>
/// The inputs of the DeleteSshPublicKey operation.
/// </summary>
public sealed record DeleteSshPublicKeyOperationRequest
{
    public required ActionDeleteSshPublicKeyRequest Body { get; init; }
}
