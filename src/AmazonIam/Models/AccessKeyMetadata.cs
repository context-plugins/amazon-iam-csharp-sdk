using System;
using System.Text.Json.Serialization;
using AmazonIam.Core.Models;
using AmazonIam.Models.Enums;

namespace AmazonIam.Models;

public record AccessKeyMetadata
{
    /// <summary>
    /// The name of the IAM user that the key is associated with.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserName")]
    public string? UserName { get; init; }

    /// <summary>
    /// The ID for this access key.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AccessKeyId")]
    public string? AccessKeyId { get; init; }

    /// <summary>
    /// The status of the access key. Active means that the key is valid for API calls; Inactive means it is not.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusAccessKeyMetadata? Status { get; init; }

    /// <summary>
    /// The date when the access key was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreateDate")]
    public DateTimeOffset? CreateDate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
