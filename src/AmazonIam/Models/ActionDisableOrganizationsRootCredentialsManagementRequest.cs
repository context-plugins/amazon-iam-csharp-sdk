using System.Text.Json.Serialization;
using AmazonIam.Core.Models;

namespace AmazonIam.Models;

public record ActionDisableOrganizationsRootCredentialsManagementRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "DisableOrganizationsRootCredentialsManagement";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2010-05-08";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
