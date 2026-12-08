using System;
using System.Text.Json.Serialization;
using AmazonIam.Core.Models;
using AmazonIam.Models.Enums;

namespace AmazonIam.Models;

public record ServiceSpecificCredentialMetadata
{
    /// <summary>
    /// The name of the IAM user associated with the service-specific credential.
    /// </summary>
    [JsonPropertyName("UserName")]
    public required string UserName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status of the service-specific credential. Active means that the key is valid for API calls, while Inactive means it is not.
    /// </summary>
    [JsonPropertyName("Status")]
    public required StatusAwsIdentityAndAccessManagementServiceSpecificCredentialApi Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The generated user name for the service-specific credential.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServiceUserName")]
    public string? ServiceUserName { get; init; }

    /// <summary>
    /// For Bedrock API keys and CloudWatch Logs API keys, this is the public portion of the credential that includes the IAM user name and a suffix containing version and creation information.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServiceCredentialAlias")]
    public string? ServiceCredentialAlias { get; init; }

    /// <summary>
    /// The date and time, in ISO 8601 date-time format, when the service-specific credential were created.
    /// </summary>
    [JsonPropertyName("CreateDate")]
    public required DateTimeOffset CreateDate { get; init; }

    /// <summary>
    /// The date and time when the service specific credential expires. This field is only present for Bedrock API keys and CloudWatch Logs API keys that were created with an expiration period.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExpirationDate")]
    public DateTimeOffset? ExpirationDate { get; init; }

    /// <summary>
    /// The unique identifier for the service-specific credential.
    /// </summary>
    [JsonPropertyName("ServiceSpecificCredentialId")]
    public required string ServiceSpecificCredentialId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the service associated with the service-specific credential.
    /// </summary>
    [JsonPropertyName("ServiceName")]
    public required string ServiceName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
