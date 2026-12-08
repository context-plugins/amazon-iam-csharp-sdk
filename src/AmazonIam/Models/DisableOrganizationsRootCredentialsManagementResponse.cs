using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIam.Core.Extensions;
using AmazonIam.Core.Models;
using AmazonIam.Models.Enums;

namespace AmazonIam.Models;

public record DisableOrganizationsRootCredentialsManagementResponse
{
    /// <summary>
    /// The unique identifier (ID) of an organization.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OrganizationId")]
    public string? OrganizationId { get; init; }

    /// <summary>
    /// The features enabled for centralized root access for member accounts in your organization.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EnabledFeatures")]
    public IReadOnlyList<EnabledFeature>? EnabledFeatures { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DisableOrganizationsRootCredentialsManagementResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return OrganizationId.ValueEquals(other.OrganizationId)
            && EnabledFeatures.ValueEquals(other.EnabledFeatures)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(OrganizationId);
        hash.AddValue(EnabledFeatures);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
