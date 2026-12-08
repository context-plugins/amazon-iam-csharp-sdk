using AmazonIam.Models;

namespace AmazonIam.Requests.LoginProfileApi;

/// <summary>
/// The inputs of the GetLoginProfile operation.
/// </summary>
public sealed record GetLoginProfileOperationRequest
{
    public required ActionGetLoginProfileRequest Body { get; init; }
}
