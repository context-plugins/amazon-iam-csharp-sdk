using System.Text.Json.Serialization;
using AmazonIam.Core.Models;

namespace AmazonIam.Models;

public record Position
{
    /// <summary>
    /// The line containing the specified position in the document.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Line")]
    public int? Line { get; init; }

    /// <summary>
    /// The column in the line containing the specified position in the document.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Column")]
    public int? Column { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
