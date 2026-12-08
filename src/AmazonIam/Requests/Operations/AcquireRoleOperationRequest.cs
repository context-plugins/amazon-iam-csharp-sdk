using AmazonIam.Models;

namespace AmazonIam.Requests.Operations;

/// <summary>
/// The inputs of the AcquireRole operation.
/// </summary>
public sealed record AcquireRoleOperationRequest
{
    public required ActionAcquireRoleRequest Body { get; init; }
}
