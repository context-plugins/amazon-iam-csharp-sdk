using System;
using System.Text.Json.Serialization;
using AmazonIam.Core.Models;

namespace AmazonIam.Models;

public record ActionGenerateOrganizationsAccessReportRequest
{
    [JsonInclude]
    [JsonPropertyName("Action")]
    public string Action { get; private init; } = "GenerateOrganizationsAccessReport";

    [JsonInclude]
    [JsonPropertyName("Version")]
    public string Version { get; private init; } = "2010-05-08";

    /// <summary>
    /// The path of the Organizations entity (root, OU, or account). You can build an entity path using the known structure of your organization. For example, assume that your account ID is 123456789012 and its parent OU ID is ou-rge0-awsabcde. The organization root ID is r-f6g7h8i9j0example and your organization ID is o-a1b2c3d4e5. Your entity path is o-a1b2c3d4e5/r-f6g7h8i9j0example/ou-rge0-awsabcde/123456789012.
    /// </summary>
    [JsonPropertyName("EntityPath")]
    public required string EntityPath
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The identifier of the Organizations service control policy (SCP). This parameter is optional. This ID is used to generate information about when an account principal that is limited by the SCP attempted to access an Amazon Web Services service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OrganizationsPolicyId")]
    public string? OrganizationsPolicyId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
