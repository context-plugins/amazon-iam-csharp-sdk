namespace AmazonIam.Requests.Profile;

/// <summary>
/// The inputs of the GetProfile operation.
/// </summary>
public sealed record GetProfileRequest
{
    /// <summary>
    /// The unique identifier of the profile.
    /// </summary>
    public required string ProfileId { get; init; }
}
