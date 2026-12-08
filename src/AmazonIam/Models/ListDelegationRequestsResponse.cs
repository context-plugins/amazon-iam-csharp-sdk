using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIam.Core.Extensions;
using AmazonIam.Core.Models;

namespace AmazonIam.Models;

public record ListDelegationRequestsResponse
{
    /// <summary>
    /// A list of delegation requests that match the specified criteria.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DelegationRequests")]
    public IReadOnlyList<DelegationRequest>? DelegationRequests { get; init; }

    /// <summary>
    /// When isTruncated is true, this element is present and contains the value to use for the Marker parameter in a subsequent pagination request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Marker")]
    public string? Marker { get; init; }

    /// <summary>
    /// A flag that indicates whether there are more items to return. If your results were truncated, you can make a subsequent pagination request using the Marker request parameter to retrieve more items.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isTruncated")]
    public bool? IsTruncated { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListDelegationRequestsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DelegationRequests.ValueEquals(other.DelegationRequests)
            && Marker.ValueEquals(other.Marker)
            && IsTruncated.ValueEquals(other.IsTruncated)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DelegationRequests);
        hash.AddValue(Marker);
        hash.AddValue(IsTruncated);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
