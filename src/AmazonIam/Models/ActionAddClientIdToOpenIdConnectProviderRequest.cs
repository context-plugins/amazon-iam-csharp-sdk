using System;
using System.Text.Json.Serialization;
using AmazonIam.Core.Models;

namespace AmazonIam.Models;

public record ActionAddClientIdToOpenIdConnectProviderRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "AddClientIDToOpenIDConnectProvider";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2010-05-08";

    /// <summary>
    /// The Amazon Resource Name (ARN) of the IAM OpenID Connect (OIDC) provider resource to add the client ID to. You can get a list of OIDC provider ARNs by using the ListOpenIDConnectProviders operation.
    /// </summary>
    [JsonPropertyName("OpenIDConnectProviderArn")]
    public required string OpenIdConnectProviderArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The client ID (also known as audience) to add to the IAM OpenID Connect provider resource.
    /// </summary>
    [JsonPropertyName("ClientID")]
    public required string ClientId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
