using System;
using System.Text.Json.Serialization;
using AmazonIam.Core.Models;

namespace AmazonIam.Models;

public record LoginProfile
{
    /// <summary>
    /// The name of the user, which can be used for signing in to the Amazon Web Services Management Console.
    /// </summary>
    [JsonPropertyName("UserName")]
    public required string UserName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The date when the password for the user was created.
    /// </summary>
    [JsonPropertyName("CreateDate")]
    public required DateTimeOffset CreateDate { get; init; }

    /// <summary>
    /// Specifies whether the user is required to set a new password on next sign-in.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PasswordResetRequired")]
    public bool? PasswordResetRequired { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
