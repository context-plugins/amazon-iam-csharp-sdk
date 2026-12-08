using AmazonIam.Models;

namespace AmazonIam.Requests.LoginProfileApi;

/// <summary>
/// The inputs of the DeleteLoginProfile operation.
/// </summary>
public sealed record DeleteLoginProfileOperationRequest
{
    public required ActionDeleteLoginProfileRequest Body { get; init; }
}
