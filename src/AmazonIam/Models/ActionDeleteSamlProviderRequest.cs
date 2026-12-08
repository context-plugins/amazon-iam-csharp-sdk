using System;
using System.Text.Json.Serialization;
using AmazonIam.Core.Models;

namespace AmazonIam.Models;

public record ActionDeleteSamlProviderRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "DeleteSAMLProvider";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2010-05-08";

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
