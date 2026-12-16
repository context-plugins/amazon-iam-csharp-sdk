using System.Text.Json.Serialization;
using AmazonIam.Core.Models;

namespace AmazonIam.Models;

public record ActionDisableOrganizationsRootCredentialsManagementRequest
{
    [JsonInclude]
    [JsonPropertyName("Action")]
    public string Action { get; private init; } = "DisableOrganizationsRootCredentialsManagement";

    [JsonInclude]
    [JsonPropertyName("Version")]
    public string Version { get; private init; } = "2010-05-08";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
