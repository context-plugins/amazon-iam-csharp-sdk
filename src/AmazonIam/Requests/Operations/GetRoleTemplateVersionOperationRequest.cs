using AmazonIam.Models;

namespace AmazonIam.Requests.Operations;

/// <summary>
/// The inputs of the GetRoleTemplateVersion operation.
/// </summary>
public sealed record GetRoleTemplateVersionOperationRequest
{
    public required ActionGetRoleTemplateVersionRequest Body { get; init; }
}
