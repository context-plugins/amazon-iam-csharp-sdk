using System.Text.Json.Serialization;
using AmazonIam.Core.Models;

namespace AmazonIam.Models;

public record ActionGetCallerIdentityRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "GetCallerIdentity";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2011-06-15";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
