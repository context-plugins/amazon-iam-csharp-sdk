using AmazonIam.Models;

namespace AmazonIam.Requests.Operations;

/// <summary>
/// The inputs of the AssumeRole operation.
/// </summary>
public sealed record AssumeRoleOperationRequest
{
    public required ActionAssumeRoleRequest Body { get; init; }
}
