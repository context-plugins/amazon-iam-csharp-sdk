using System.Text.Json.Serialization;
using AmazonIam.Core.Models;

namespace AmazonIam.Models;

public record PolicyRole
{
    /// <summary>
    /// The name (friendly name, not ARN) identifying the role.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RoleName")]
    public string? RoleName { get; init; }

    /// <summary>
    /// The stable and unique string identifying the role. For more information about IDs, see IAM identifiers in the IAM User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RoleId")]
    public string? RoleId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
