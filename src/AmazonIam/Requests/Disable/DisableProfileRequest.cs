namespace AmazonIam.Requests.Disable;

/// <summary>
/// The inputs of the DisableProfile operation.
/// </summary>
public sealed record DisableProfileRequest
{
    /// <summary>
    /// The unique identifier of the profile.
    /// </summary>
    public required string ProfileId { get; init; }
}
