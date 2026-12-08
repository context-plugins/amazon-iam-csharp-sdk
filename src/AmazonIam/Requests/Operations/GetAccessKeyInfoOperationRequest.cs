using AmazonIam.Models;

namespace AmazonIam.Requests.Operations;

/// <summary>
/// The inputs of the GetAccessKeyInfo operation.
/// </summary>
public sealed record GetAccessKeyInfoOperationRequest
{
    public required ActionGetAccessKeyInfoRequest Body { get; init; }
}
