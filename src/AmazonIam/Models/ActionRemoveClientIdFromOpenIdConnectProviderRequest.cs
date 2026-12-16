using System;
using System.Text.Json.Serialization;
using AmazonIam.Core.Models;

namespace AmazonIam.Models;

public record ActionRemoveClientIdFromOpenIdConnectProviderRequest
{
    [JsonInclude]
    [JsonPropertyName("Action")]
    public string Action { get; private init; } = "RemoveClientIDFromOpenIDConnectProvider";

    [JsonInclude]
    [JsonPropertyName("Version")]
    public string Version { get; private init; } = "2010-05-08";

    /// <summary>
    /// The Amazon Resource Name (ARN) of the IAM OIDC provider resource to remove the client ID from. You can get a list of OIDC provider ARNs by using the ListOpenIDConnectProviders operation. For more information about ARNs, see Amazon Resource Names (ARNs) in the Amazon Web Services General Reference.
    /// </summary>
    [JsonPropertyName("OpenIDConnectProviderArn")]
    public required string OpenIdConnectProviderArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The client ID (also known as audience) to remove from the IAM OIDC provider resource. For more information about client IDs, see CreateOpenIDConnectProvider.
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
