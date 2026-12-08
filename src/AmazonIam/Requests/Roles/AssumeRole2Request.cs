using AmazonIam.Models;

namespace AmazonIam.Requests.Roles;

/// <summary>
/// The inputs of the AssumeRole2 operation.
/// </summary>
public sealed record AssumeRole2Request
{
    public required ActionAssumeRoleRequest Body { get; init; }
}
