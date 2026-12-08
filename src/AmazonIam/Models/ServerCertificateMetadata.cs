using System;
using System.Text.Json.Serialization;
using AmazonIam.Core.Models;

namespace AmazonIam.Models;

public record ServerCertificateMetadata
{
    /// <summary>
    /// The path to the server certificate. For more information about paths, see IAM identifiers in the IAM User Guide.
    /// </summary>
    [JsonPropertyName("Path")]
    public required string Path
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name that identifies the server certificate.
    /// </summary>
    [JsonPropertyName("ServerCertificateName")]
    public required string ServerCertificateName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The stable and unique string identifying the server certificate. For more information about IDs, see IAM identifiers in the IAM User Guide.
    /// </summary>
    [JsonPropertyName("ServerCertificateId")]
    public required string ServerCertificateId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) specifying the server certificate. For more information about ARNs and how to use them in policies, see IAM identifiers in the IAM User Guide.
    /// </summary>
    [JsonPropertyName("Arn")]
    public required string Arn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The date when the server certificate was uploaded.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UploadDate")]
    public DateTimeOffset? UploadDate { get; init; }

    /// <summary>
    /// The date on which the certificate is set to expire.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Expiration")]
    public DateTimeOffset? Expiration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
