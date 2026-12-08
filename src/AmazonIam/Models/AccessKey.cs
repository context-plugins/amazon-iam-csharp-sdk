using System;
using System.Text.Json.Serialization;
using AmazonIam.Core.Models;
using AmazonIam.Models.Enums;

namespace AmazonIam.Models;

public record AccessKey
{
    /// <summary>
    /// The name of the IAM user that the access key is associated with.
    /// </summary>
    [JsonPropertyName("UserName")]
    public required string UserName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID for this access key.
    /// </summary>
    [JsonPropertyName("AccessKeyId")]
    public required string AccessKeyId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status of the access key. Active means that the key is valid for API calls, while Inactive means it is not.
    /// </summary>
    [JsonPropertyName("Status")]
    public required Status Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The secret key used to sign requests.
    /// </summary>
    [JsonPropertyName("SecretAccessKey")]
    public required string SecretAccessKey
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The date when the access key was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreateDate")]
    public DateTimeOffset? CreateDate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
