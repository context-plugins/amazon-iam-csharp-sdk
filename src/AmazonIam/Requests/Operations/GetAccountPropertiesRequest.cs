using AmazonIam.Models;

namespace AmazonIam.Requests.Operations;

/// <summary>
/// The inputs of the GetAccountProperties operation.
/// </summary>
public sealed record GetAccountPropertiesRequest
{
    public required ActionGetAccountPropertiesRequest Body { get; init; }
}
