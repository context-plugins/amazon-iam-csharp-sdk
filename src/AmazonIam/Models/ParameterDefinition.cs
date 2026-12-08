using System;
using System.Text.Json.Serialization;
using AmazonIam.Core.Models;
using AmazonIam.Models.Enums;

namespace AmazonIam.Models;

public record ParameterDefinition
{
    /// <summary>
    /// The name of the parameter.
    /// </summary>
    [JsonPropertyName("Name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The data type of the parameter. Valid values are String, StringList, Number, NumberList, Arn, and ArnList.
    /// </summary>
    [JsonPropertyName("Type")]
    public required TypeAwsIdentityAndAccessManagementOperationsApi Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An optional subtype that further constrains the values that are allowed for the parameter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubType")]
    public string? SubType { get; init; }

    /// <summary>
    /// A description of the parameter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// Specifies whether you must supply a value for the parameter when you create a role from the template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsRequired")]
    public bool? IsRequired { get; init; }

    /// <summary>
    /// The value that the service uses for the parameter when you do not supply one.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DefaultValue")]
    public string? DefaultValue { get; init; }

    /// <summary>
    /// Specifies whether you can change the parameter value after you create the role.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Immutable")]
    public bool? Immutable { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
