using System.Text.Json.Serialization;
using AmazonIam.Core.Models;

namespace AmazonIam.Models;

public record ActionGetCallerIdentityRequest
{
    [JsonInclude]
    [JsonPropertyName("Action")]
    public string Action { get; private init; } = "GetCallerIdentity";

    [JsonInclude]
    [JsonPropertyName("Version")]
    public string Version { get; private init; } = "2011-06-15";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
