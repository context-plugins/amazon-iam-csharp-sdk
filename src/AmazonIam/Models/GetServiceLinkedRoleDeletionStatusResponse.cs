using System;
using System.Text.Json.Serialization;
using AmazonIam.Core.Models;
using AmazonIam.Models.Enums;

namespace AmazonIam.Models;

public record GetServiceLinkedRoleDeletionStatusResponse
{
    /// <summary>
    /// The status of the deletion.
    /// </summary>
    [JsonPropertyName("Status")]
    public required StatusAwsIdentityAndAccessManagementOperationsApi Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Reason")]
    public DeletionTaskFailureReasonType? Reason { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
