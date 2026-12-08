using AmazonIam.Models;

namespace AmazonIam.Requests.Operations;

/// <summary>
/// The inputs of the AssumeRoleWithSaml operation.
/// </summary>
public sealed record AssumeRoleWithSamlOperationRequest
{
    public required ActionAssumeRoleWithSamlRequest Body { get; init; }
}
