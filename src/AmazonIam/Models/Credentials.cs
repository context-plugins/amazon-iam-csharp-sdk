using System;
using System.Text.Json.Serialization;
using AmazonIam.Core.Models;

namespace AmazonIam.Models;

public record Credentials
{
    /// <summary>
    /// The access key ID that identifies the temporary security credentials.
    /// </summary>
    [JsonPropertyName("AccessKeyId")]
    public required string AccessKeyId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The secret access key that can be used to sign requests.
    /// </summary>
    [JsonPropertyName("SecretAccessKey")]
    public required string SecretAccessKey
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The token that users must pass to the service API to use the temporary credentials.
    /// </summary>
    [JsonPropertyName("SessionToken")]
    public required string SessionToken
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The date on which the current credentials expire.
    /// </summary>
    [JsonPropertyName("Expiration")]
    public required DateTimeOffset Expiration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
