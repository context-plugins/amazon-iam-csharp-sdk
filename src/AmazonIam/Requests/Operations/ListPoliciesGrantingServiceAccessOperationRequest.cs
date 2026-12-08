using AmazonIam.Models;

namespace AmazonIam.Requests.Operations;

/// <summary>
/// The inputs of the ListPoliciesGrantingServiceAccess operation.
/// </summary>
public sealed record ListPoliciesGrantingServiceAccessOperationRequest
{
    public required ActionListPoliciesGrantingServiceAccessRequest Body { get; init; }
}
