using AmazonIam.Models;

namespace AmazonIam.Requests.Operations;

/// <summary>
/// The inputs of the DeleteAccountAlias operation.
/// </summary>
public sealed record DeleteAccountAliasOperationRequest
{
    public required ActionDeleteAccountAliasRequest Body { get; init; }
}
