namespace AmazonIam.Requests.Profile;

/// <summary>
/// The inputs of the DeleteProfile operation.
/// </summary>
public sealed record DeleteProfileRequest
{
    /// <summary>
    /// The unique identifier of the profile.
    /// </summary>
    public required string ProfileId { get; init; }
}
