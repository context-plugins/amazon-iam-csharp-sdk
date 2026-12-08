using AmazonIam.Models;

namespace AmazonIam.Requests.LoginProfileApi;

/// <summary>
/// The inputs of the UpdateLoginProfile operation.
/// </summary>
public sealed record UpdateLoginProfileOperationRequest
{
    public required ActionUpdateLoginProfileRequest Body { get; init; }
}
