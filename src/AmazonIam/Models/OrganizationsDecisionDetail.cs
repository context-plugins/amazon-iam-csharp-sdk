using System.Text.Json.Serialization;
using AmazonIam.Core.Models;

namespace AmazonIam.Models;

public record OrganizationsDecisionDetail
{
    /// <summary>
    /// Specifies whether the simulated operation is allowed by the Organizations service control policies that impact the simulated user's account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AllowedByOrganizations")]
    public bool? AllowedByOrganizations { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
