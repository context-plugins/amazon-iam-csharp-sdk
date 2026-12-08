using AmazonIam.Models;

namespace AmazonIam.Requests.Profile;

/// <summary>
/// The inputs of the CreateProfile2 operation.
/// </summary>
public sealed record CreateProfile2Request
{
    public ProfilesRequest? Body { get; init; }
}
