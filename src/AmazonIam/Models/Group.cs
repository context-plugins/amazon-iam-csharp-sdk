using System;
using System.Text.Json.Serialization;
using AmazonIam.Core.Models;

namespace AmazonIam.Models;

public record Group
{
    /// <summary>
    /// The path to the group. For more information about paths, see IAM identifiers in the IAM User Guide.
    /// </summary>
    [JsonPropertyName("Path")]
    public required string Path
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The friendly name that identifies the group.
    /// </summary>
    [JsonPropertyName("GroupName")]
    public required string GroupName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The stable and unique string identifying the group. For more information about IDs, see IAM identifiers in the IAM User Guide.
    /// </summary>
    [JsonPropertyName("GroupId")]
    public required string GroupId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) specifying the group. For more information about ARNs and how to use them in policies, see IAM identifiers in the IAM User Guide.
    /// </summary>
    [JsonPropertyName("Arn")]
    public required string Arn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The date and time, in ISO 8601 date-time format, when the group was created.
    /// </summary>
    [JsonPropertyName("CreateDate")]
    public required DateTimeOffset CreateDate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
