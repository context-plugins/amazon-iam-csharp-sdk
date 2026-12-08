using System;
using System.Text.Json.Serialization;
using AmazonIam.Core.Models;

namespace AmazonIam.Models;

public record DeleteSamlProviderRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the SAML provider to delete.
    /// </summary>
    [JsonPropertyName("SAMLProviderArn")]
    public required string SamlProviderArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
