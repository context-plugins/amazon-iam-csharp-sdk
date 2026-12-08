using AmazonIam.Models;

namespace AmazonIam.Requests.Operations;

/// <summary>
/// The inputs of the CreateAccountAlias operation.
/// </summary>
public sealed record CreateAccountAliasOperationRequest
{
    public required ActionCreateAccountAliasRequest Body { get; init; }
}
