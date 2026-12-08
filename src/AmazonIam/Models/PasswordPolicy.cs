using System.Text.Json.Serialization;
using AmazonIam.Core.Models;

namespace AmazonIam.Models;

public record PasswordPolicy
{
    /// <summary>
    /// Minimum length to require for IAM user passwords.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MinimumPasswordLength")]
    public int? MinimumPasswordLength { get; init; }

    /// <summary>
    /// Specifies whether IAM user passwords must contain at least one of the following symbols: ! @ # $ % ^ &amp; * ( ) _ + - = [ ] { } | '
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RequireSymbols")]
    public bool? RequireSymbols { get; init; }

    /// <summary>
    /// Specifies whether IAM user passwords must contain at least one numeric character (0 to 9).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RequireNumbers")]
    public bool? RequireNumbers { get; init; }

    /// <summary>
    /// Specifies whether IAM user passwords must contain at least one uppercase character (A to Z).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RequireUppercaseCharacters")]
    public bool? RequireUppercaseCharacters { get; init; }

    /// <summary>
    /// Specifies whether IAM user passwords must contain at least one lowercase character (a to z).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RequireLowercaseCharacters")]
    public bool? RequireLowercaseCharacters { get; init; }

    /// <summary>
    /// Specifies whether IAM users are allowed to change their own password. Gives IAM users permissions to iam:ChangePassword for only their user and to the iam:GetAccountPasswordPolicy action. This option does not attach a permissions policy to each user, rather the permissions are applied at the account-level for all users by IAM.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AllowUsersToChangePassword")]
    public bool? AllowUsersToChangePassword { get; init; }

    /// <summary>
    /// Indicates whether passwords in the account expire. Returns true if MaxPasswordAge contains a value greater than 0. Returns false if MaxPasswordAge is 0 or not present.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExpirePasswords")]
    public bool? ExpirePasswords { get; init; }

    /// <summary>
    /// The number of days that an IAM user password is valid.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxPasswordAge")]
    public int? MaxPasswordAge { get; init; }

    /// <summary>
    /// Specifies the number of previous passwords that IAM users are prevented from reusing.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PasswordReusePrevention")]
    public int? PasswordReusePrevention { get; init; }

    /// <summary>
    /// Specifies whether IAM users are prevented from setting a new password via the Amazon Web Services Management Console after their password has expired. The IAM user cannot access the console until an administrator resets the password. IAM users with iam:ChangePassword permission and active access keys can reset their own expired console password using the CLI or API.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HardExpiry")]
    public bool? HardExpiry { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
