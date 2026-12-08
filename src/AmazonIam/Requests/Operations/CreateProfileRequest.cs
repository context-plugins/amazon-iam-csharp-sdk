using AmazonIam.Models;

namespace AmazonIam.Requests.Operations;

/// <summary>
/// The inputs of the CreateProfile operation.
/// </summary>
public sealed record CreateProfileRequest
{
    public ProfilesRequest? Body { get; init; }
}
