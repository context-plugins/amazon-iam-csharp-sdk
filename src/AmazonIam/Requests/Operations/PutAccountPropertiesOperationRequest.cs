using AmazonIam.Models;

namespace AmazonIam.Requests.Operations;

/// <summary>
/// The inputs of the PutAccountProperties operation.
/// </summary>
public sealed record PutAccountPropertiesOperationRequest
{
    public required ActionPutAccountPropertiesRequest Body { get; init; }
}
