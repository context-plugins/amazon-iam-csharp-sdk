using System.Text.Json.Serialization;
using AmazonIam.Core.Models;
using AmazonIam.Models.Enums;

namespace AmazonIam.Models;

public record GetHumanReadableSummaryResponse
{
    /// <summary>
    /// Summary content in the specified locale. Summary content is non-empty only if the SummaryState is AVAILABLE.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SummaryContent")]
    public string? SummaryContent { get; init; }

    /// <summary>
    /// The locale that this response was generated for. This maps to the input locale.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Locale")]
    public string? Locale { get; init; }

    /// <summary>
    /// State of summary generation. This generation process is asynchronous and this attribute indicates the state of the generation process.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SummaryState")]
    public SummaryState? SummaryState { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
