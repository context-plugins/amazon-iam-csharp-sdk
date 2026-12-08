using System;
using System.Text.Json.Serialization;
using AmazonIam.Core.Models;

namespace AmazonIam.Models;

public record ActionGetPolicyRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "GetPolicy";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2010-05-08";

    /// <summary>
    /// The Amazon Resource Name (ARN) of the managed policy that you want information about. For more information about ARNs, see Amazon Resource Names (ARNs) in the Amazon Web Services General Reference.
    /// </summary>
    [JsonPropertyName("PolicyArn")]
    public required string PolicyArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
