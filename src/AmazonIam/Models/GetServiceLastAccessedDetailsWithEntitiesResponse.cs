using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIam.Core.Extensions;
using AmazonIam.Core.Models;
using AmazonIam.Models.Enums;

namespace AmazonIam.Models;

public record GetServiceLastAccessedDetailsWithEntitiesResponse
{
    /// <summary>
    /// The status of the job.
    /// </summary>
    [JsonPropertyName("JobStatus")]
    public required JobStatus JobStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The date and time, in ISO 8601 date-time format, when the report job was created.
    /// </summary>
    [JsonPropertyName("JobCreationDate")]
    public required DateTimeOffset JobCreationDate { get; init; }

    /// <summary>
    /// The date and time, in ISO 8601 date-time format, when the generated report job was completed or failed. This field is null if the job is still in progress, as indicated by a job status value of IN_PROGRESS.
    /// </summary>
    [JsonPropertyName("JobCompletionDate")]
    public required DateTimeOffset JobCompletionDate { get; init; }

    /// <summary>
    /// An EntityDetailsList object that contains details about when an IAM entity (user or role) used group or policy permissions in an attempt to access the specified Amazon Web Services service.
    /// </summary>
    [JsonPropertyName("EntityDetailsList")]
    public required IReadOnlyList<EntityDetails> EntityDetailsList
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A flag that indicates whether there are more items to return. If your results were truncated, you can make a subsequent pagination request using the Marker request parameter to retrieve more items. Note that IAM might return fewer than the MaxItems number of results even when there are more results available. We recommend that you check IsTruncated after every call to ensure that you receive all your results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsTruncated")]
    public bool? IsTruncated { get; init; }

    /// <summary>
    /// When IsTruncated is true, this element is present and contains the value to use for the Marker parameter in a subsequent pagination request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Marker")]
    public string? Marker { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Error")]
    public ErrorDetails? Error { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetServiceLastAccessedDetailsWithEntitiesResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return JobStatus.ValueEquals(other.JobStatus)
            && JobCreationDate.ValueEquals(other.JobCreationDate)
            && JobCompletionDate.ValueEquals(other.JobCompletionDate)
            && EntityDetailsList.ValueEquals(other.EntityDetailsList)
            && IsTruncated.ValueEquals(other.IsTruncated)
            && Marker.ValueEquals(other.Marker)
            && Error.ValueEquals(other.Error)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(JobStatus);
        hash.AddValue(JobCreationDate);
        hash.AddValue(JobCompletionDate);
        hash.AddValue(EntityDetailsList);
        hash.AddValue(IsTruncated);
        hash.AddValue(Marker);
        hash.AddValue(Error);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
