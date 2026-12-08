using System;
using System.Text.Json.Serialization;
using AmazonIam.Core.Models;
using AmazonIam.Models.Enums;

namespace AmazonIam.Models;

public record SigningCertificate
{
    /// <summary>
    /// The name of the user the signing certificate is associated with.
    /// </summary>
    [JsonPropertyName("UserName")]
    public required string UserName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID for the signing certificate.
    /// </summary>
    [JsonPropertyName("CertificateId")]
    public required string CertificateId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The contents of the signing certificate.
    /// </summary>
    [JsonPropertyName("CertificateBody")]
    public required string CertificateBody
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status of the signing certificate. Active means that the key is valid for API calls, while Inactive means it is not.
    /// </summary>
    [JsonPropertyName("Status")]
    public required StatusSigningCertificate Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The date when the signing certificate was uploaded.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UploadDate")]
    public DateTimeOffset? UploadDate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
