using AmazonIam.Models;

namespace AmazonIam.Requests.LoginProfileApi;

/// <summary>
/// The inputs of the CreateLoginProfile operation.
/// </summary>
public sealed record CreateLoginProfileOperationRequest
{
    public required ActionCreateLoginProfileRequest Body { get; init; }
}
