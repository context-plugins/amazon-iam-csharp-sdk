using AmazonIam.Models;

namespace AmazonIam.Requests.Operations;

/// <summary>
/// The inputs of the PutAttributeMapping operation.
/// </summary>
public sealed record PutAttributeMappingRequest
{
    /// <summary>
    /// The unique identifier of the profile.
    /// </summary>
    public required string ProfileId { get; init; }

    public ProfilesMappingsRequest? Body { get; init; }
}
