using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIam.Core.Extensions;
using AmazonIam.Core.Models;

namespace AmazonIam.Models;

public record GetAccountAuthorizationDetailsResponse
{
    /// <summary>
    /// A list containing information about IAM users.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserDetailList")]
    public IReadOnlyList<UserDetail>? UserDetailList { get; init; }

    /// <summary>
    /// A list containing information about IAM groups.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GroupDetailList")]
    public IReadOnlyList<GroupDetail>? GroupDetailList { get; init; }

    /// <summary>
    /// A list containing information about IAM roles.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RoleDetailList")]
    public IReadOnlyList<RoleDetail>? RoleDetailList { get; init; }

    /// <summary>
    /// A list containing information about managed policies.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Policies")]
    public IReadOnlyList<ManagedPolicyDetail>? Policies { get; init; }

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

    public virtual bool Equals(GetAccountAuthorizationDetailsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return UserDetailList.ValueEquals(other.UserDetailList)
            && GroupDetailList.ValueEquals(other.GroupDetailList)
            && RoleDetailList.ValueEquals(other.RoleDetailList)
            && Policies.ValueEquals(other.Policies)
            && IsTruncated.ValueEquals(other.IsTruncated)
            && Marker.ValueEquals(other.Marker)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(UserDetailList);
        hash.AddValue(GroupDetailList);
        hash.AddValue(RoleDetailList);
        hash.AddValue(Policies);
        hash.AddValue(IsTruncated);
        hash.AddValue(Marker);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
