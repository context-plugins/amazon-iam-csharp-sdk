using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIam.Core.Extensions;
using AmazonIam.Core.Models;

namespace AmazonIam.Models;

public record ListOpenIdConnectProvidersResponse
{
    /// <summary>
    /// The list of IAM OIDC provider resource objects defined in the Amazon Web Services account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpenIDConnectProviderList")]
    public IReadOnlyList<OpenIdConnectProviderListEntry>? OpenIdConnectProviderList { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListOpenIdConnectProvidersResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return OpenIdConnectProviderList.ValueEquals(other.OpenIdConnectProviderList)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(OpenIdConnectProviderList);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
