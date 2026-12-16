using System;
using System.Text.Json.Serialization;
using AmazonIam.Core.Models;

namespace AmazonIam.Models;

public record ActionDeleteGroupPolicyRequest
{
    [JsonInclude]
    [JsonPropertyName("Action")]
    public string Action { get; private init; } = "DeleteGroupPolicy";

    [JsonInclude]
    [JsonPropertyName("Version")]
    public string Version { get; private init; } = "2010-05-08";

    /// <summary>
    /// The name (friendly name, not ARN) identifying the group that the policy is embedded in. This parameter allows (through its regex pattern) a string of characters consisting of upper and lowercase alphanumeric characters with no spaces. You can also include any of the following characters: _+=,.@-
    /// </summary>
    [JsonPropertyName("GroupName")]
    public required string GroupName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name identifying the policy document to delete. This parameter allows (through its regex pattern) a string of characters consisting of upper and lowercase alphanumeric characters with no spaces. You can also include any of the following characters: _+=,.@-
    /// </summary>
    [JsonPropertyName("PolicyName")]
    public required string PolicyName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
