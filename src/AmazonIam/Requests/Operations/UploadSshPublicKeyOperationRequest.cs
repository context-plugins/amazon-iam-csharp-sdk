using AmazonIam.Models;

namespace AmazonIam.Requests.Operations;

/// <summary>
/// The inputs of the UploadSshPublicKey operation.
/// </summary>
public sealed record UploadSshPublicKeyOperationRequest
{
    public required ActionUploadSshPublicKeyRequest Body { get; init; }
}
