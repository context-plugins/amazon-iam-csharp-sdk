using AmazonIam.Models;

namespace AmazonIam.Requests.Operations;

/// <summary>
/// The inputs of the AssumeRoleWithWebIdentity operation.
/// </summary>
public sealed record AssumeRoleWithWebIdentityOperationRequest
{
    public required ActionAssumeRoleWithWebIdentityRequest Body { get; init; }
}
