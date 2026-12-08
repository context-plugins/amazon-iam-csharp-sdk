using AmazonIam.Models;

namespace AmazonIam.Requests.SshPublicKeyApi;

/// <summary>
/// The inputs of the ListSshPublicKeys operation.
/// </summary>
public sealed record ListSshPublicKeysOperationRequest
{
    public required ActionListSshPublicKeysRequest Body { get; init; }
}
