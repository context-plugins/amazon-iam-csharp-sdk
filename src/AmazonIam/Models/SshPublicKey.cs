using System;
using System.Text.Json.Serialization;
using AmazonIam.Core.Models;
using AmazonIam.Models.Enums;

namespace AmazonIam.Models;

public record SshPublicKey
{
    /// <summary>
    /// The name of the IAM user associated with the SSH public key.
    /// </summary>
    [JsonPropertyName("UserName")]
    public required string UserName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier for the SSH public key.
    /// </summary>
    [JsonPropertyName("SSHPublicKeyId")]
    public required string SshPublicKeyId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The MD5 message digest of the SSH public key.
    /// </summary>
    [JsonPropertyName("Fingerprint")]
    public required string Fingerprint
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The SSH public key.
    /// </summary>
    [JsonPropertyName("SSHPublicKeyBody")]
    public required string SshPublicKeyBody
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status of the SSH public key. Active means that the key can be used for authentication with an CodeCommit repository. Inactive means that the key cannot be used.
    /// </summary>
    [JsonPropertyName("Status")]
    public required StatusSshPublicKey Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The date and time, in ISO 8601 date-time format, when the SSH public key was uploaded.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UploadDate")]
    public DateTimeOffset? UploadDate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
