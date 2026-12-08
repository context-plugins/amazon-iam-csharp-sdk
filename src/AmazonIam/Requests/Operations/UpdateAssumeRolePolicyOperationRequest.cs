using AmazonIam.Models;

namespace AmazonIam.Requests.Operations;

/// <summary>
/// The inputs of the UpdateAssumeRolePolicy operation.
/// </summary>
public sealed record UpdateAssumeRolePolicyOperationRequest
{
    public required ActionUpdateAssumeRolePolicyRequest Body { get; init; }
}
