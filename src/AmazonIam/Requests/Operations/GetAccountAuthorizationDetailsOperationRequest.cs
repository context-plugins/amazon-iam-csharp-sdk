using AmazonIam.Models;

namespace AmazonIam.Requests.Operations;

/// <summary>
/// The inputs of the GetAccountAuthorizationDetails operation.
/// </summary>
public sealed record GetAccountAuthorizationDetailsOperationRequest
{
    public required ActionGetAccountAuthorizationDetailsRequest Body { get; init; }
}
