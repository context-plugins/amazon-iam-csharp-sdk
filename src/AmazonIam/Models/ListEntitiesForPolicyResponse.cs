using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIam.Core.Extensions;
using AmazonIam.Core.Models;

namespace AmazonIam.Models;

public record ListEntitiesForPolicyResponse
{
    /// <summary>
    /// A list of IAM groups that the policy is attached to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PolicyGroups")]
    public IReadOnlyList<PolicyGroup>? PolicyGroups { get; init; }

    /// <summary>
    /// A list of IAM users that the policy is attached to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PolicyUsers")]
    public IReadOnlyList<PolicyUser>? PolicyUsers { get; init; }

    /// <summary>
    /// A list of IAM roles that the policy is attached to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PolicyRoles")]
    public IReadOnlyList<PolicyRole>? PolicyRoles { get; init; }

    /// <summary>
    /// A flag that indicates whether there are more items to return. If your results were truncated, you can make a subsequent pagination request using the Marker request parameter to retrieve more items. Note that IAM might return fewer than the MaxItems number of results even when there are more results available. We recommend that you check IsTruncated after every call to ensure that you receive all your results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsTruncated")]
    public bool? IsTruncated { get; init; }

    /// <summary>
    /// When IsTruncated is true, this element is present and contains the value to use for the Marker parameter in a subsequent pagination request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Marker")]
    public string? Marker { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListEntitiesForPolicyResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PolicyGroups.ValueEquals(other.PolicyGroups)
            && PolicyUsers.ValueEquals(other.PolicyUsers)
            && PolicyRoles.ValueEquals(other.PolicyRoles)
            && IsTruncated.ValueEquals(other.IsTruncated)
            && Marker.ValueEquals(other.Marker)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PolicyGroups);
        hash.AddValue(PolicyUsers);
        hash.AddValue(PolicyRoles);
        hash.AddValue(IsTruncated);
        hash.AddValue(Marker);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
