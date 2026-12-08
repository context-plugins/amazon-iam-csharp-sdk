using System;
using System.Text.Json.Serialization;
using AmazonIam.Core.Models;

namespace AmazonIam.Models;

public record ActionCreateAccountAliasRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "CreateAccountAlias";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2010-05-08";

    /// <summary>
    /// The account alias to create. This parameter allows (through its regex pattern) a string of characters consisting of lowercase letters, digits, and dashes. You cannot start or finish with a dash, nor can you have two dashes in a row.
    /// </summary>
    [JsonPropertyName("AccountAlias")]
    public required string AccountAlias
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
