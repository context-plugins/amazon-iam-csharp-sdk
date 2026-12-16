using System;
using System.Text.Json.Serialization;
using AmazonIam.Core.Models;
using AmazonIam.Models.Enums;

namespace AmazonIam.Models;

public record ActionGetSshPublicKeyRequest
{
    [JsonInclude]
    [JsonPropertyName("Action")]
    public string Action { get; private init; } = "GetSSHPublicKey";

    [JsonInclude]
    [JsonPropertyName("Version")]
    public string Version { get; private init; } = "2010-05-08";

    /// <summary>
    /// The name of the IAM user associated with the SSH public key. This parameter allows (through its regex pattern) a string of characters consisting of upper and lowercase alphanumeric characters with no spaces. You can also include any of the following characters: _+=,.@-
    /// </summary>
    [JsonPropertyName("UserName")]
    public required string UserName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier for the SSH public key. This parameter allows (through its regex pattern) a string of characters that can consist of any upper or lowercased letter or digit.
    /// </summary>
    [JsonPropertyName("SSHPublicKeyId")]
    public required string SshPublicKeyId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specifies the public key encoding format to use in the response. To retrieve the public key in ssh-rsa format, use SSH. To retrieve the public key in PEM format, use PEM.
    /// </summary>
    [JsonPropertyName("Encoding")]
    public required Encoding Encoding
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
