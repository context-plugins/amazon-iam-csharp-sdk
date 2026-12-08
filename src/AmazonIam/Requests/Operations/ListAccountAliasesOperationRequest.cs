using AmazonIam.Models;

namespace AmazonIam.Requests.Operations;

/// <summary>
/// The inputs of the ListAccountAliases operation.
/// </summary>
public sealed record ListAccountAliasesOperationRequest
{
    public required ActionListAccountAliasesRequest Body { get; init; }
}
