using System.Text.Json.Serialization;
using AmazonIam.Core.Models;

namespace AmazonIam.Models;

public record ActionGetAccountPasswordPolicyRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "GetAccountPasswordPolicy";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2010-05-08";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
