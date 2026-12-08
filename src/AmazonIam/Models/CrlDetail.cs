using System.Text.Json.Serialization;
using AmazonIam.Core.Models;

namespace AmazonIam.Models;

public record CrlDetail
{
    /// <summary>
    /// The unique identifier of the certificate revocation list (CRL).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("crlId")]
    public string? CrlId { get; init; }

    /// <summary>
    /// The ARN of the certificate revocation list (CRL).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("crlArn")]
    public string? CrlArn { get; init; }

    /// <summary>
    /// The name of the certificate revocation list (CRL).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// Indicates whether the certificate revocation list (CRL) is enabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enabled")]
    public bool? Enabled { get; init; }

    /// <summary>
    /// The state of the certificate revocation list (CRL) after a read or write operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("crlData")]
    public string? CrlData { get; init; }

    /// <summary>
    /// The ARN of the TrustAnchor the certificate revocation list (CRL) will provide revocation for.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("trustAnchorArn")]
    public string? TrustAnchorArn { get; init; }

    /// <summary>
    /// The ISO-8601 timestamp when the certificate revocation list (CRL) was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdAt")]
    public string? CreatedAt { get; init; }

    /// <summary>
    /// The ISO-8601 timestamp when the certificate revocation list (CRL) was last updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updatedAt")]
    public string? UpdatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
