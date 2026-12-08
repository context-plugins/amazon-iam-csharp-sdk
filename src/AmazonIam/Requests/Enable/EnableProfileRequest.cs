namespace AmazonIam.Requests.Enable;

/// <summary>
/// The inputs of the EnableProfile operation.
/// </summary>
public sealed record EnableProfileRequest
{
    /// <summary>
    /// The unique identifier of the profile.
    /// </summary>
    public required string ProfileId { get; init; }
}
