using AmazonIam.Models;

namespace AmazonIam.Requests.Profile;

/// <summary>
/// The inputs of the UpdateProfile operation.
/// </summary>
public sealed record UpdateProfileRequest
{
    /// <summary>
    /// The unique identifier of the profile.
    /// </summary>
    public required string ProfileId { get; init; }

    public ProfileRequest? Body { get; init; }
}
