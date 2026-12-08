using AmazonIam.Models;

namespace AmazonIam.Requests.Operations;

/// <summary>
/// The inputs of the UpdateRoleDescription operation.
/// </summary>
public sealed record UpdateRoleDescriptionOperationRequest
{
    public required ActionUpdateRoleDescriptionRequest Body { get; init; }
}
