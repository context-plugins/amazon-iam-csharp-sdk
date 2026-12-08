using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIam.Core.Extensions;
using AmazonIam.Core.Models;

namespace AmazonIam.Models;

public record ServiceLastAccessed
{
    /// <summary>
    /// The name of the service in which access was attempted.
    /// </summary>
    [JsonPropertyName("ServiceName")]
    public required string ServiceName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The date and time, in ISO 8601 date-time format, when an authenticated entity most recently attempted to access the service. Amazon Web Services does not report unauthenticated requests. This field is null if no IAM entities attempted to access the service within the tracking period.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastAuthenticated")]
    public DateTimeOffset? LastAuthenticated { get; init; }

    /// <summary>
    /// The namespace of the service in which access was attempted. To learn the service namespace of a service, see Actions, resources, and condition keys for Amazon Web Services services in the Service Authorization Reference. Choose the name of the service to view details for that service. In the first paragraph, find the service prefix. For example, (service prefix: a4b). For more information about service namespaces, see Amazon Web Services Service Namespaces in the Amazon Web Services General Reference.
    /// </summary>
    [JsonPropertyName("ServiceNamespace")]
    public required string ServiceNamespace
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN of the authenticated entity (user or role) that last attempted to access the service. Amazon Web Services does not report unauthenticated requests. This field is null if no IAM entities attempted to access the service within the tracking period.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastAuthenticatedEntity")]
    public string? LastAuthenticatedEntity { get; init; }

    /// <summary>
    /// The Region from which the authenticated entity (user or role) last attempted to access the service. Amazon Web Services does not report unauthenticated requests. This field is null if no IAM entities attempted to access the service within the tracking period.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastAuthenticatedRegion")]
    public string? LastAuthenticatedRegion { get; init; }

    /// <summary>
    /// The total number of authenticated principals (root user, IAM users, or IAM roles) that have attempted to access the service. This field is null if no principals attempted to access the service within the tracking period.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalAuthenticatedEntities")]
    public int? TotalAuthenticatedEntities { get; init; }

    /// <summary>
    /// An object that contains details about the most recent attempt to access a tracked action within the service. This field is null if there no tracked actions or if the principal did not use the tracked actions within the tracking period. This field is also null if the report was generated at the service level and not the action level. For more information, see the Granularity field in GenerateServiceLastAccessedDetails.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TrackedActionsLastAccessed")]
    public IReadOnlyList<TrackedActionLastAccessed>? TrackedActionsLastAccessed { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ServiceLastAccessed? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ServiceName.ValueEquals(other.ServiceName)
            && LastAuthenticated.ValueEquals(other.LastAuthenticated)
            && ServiceNamespace.ValueEquals(other.ServiceNamespace)
            && LastAuthenticatedEntity.ValueEquals(other.LastAuthenticatedEntity)
            && LastAuthenticatedRegion.ValueEquals(other.LastAuthenticatedRegion)
            && TotalAuthenticatedEntities.ValueEquals(other.TotalAuthenticatedEntities)
            && TrackedActionsLastAccessed.ValueEquals(other.TrackedActionsLastAccessed)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ServiceName);
        hash.AddValue(LastAuthenticated);
        hash.AddValue(ServiceNamespace);
        hash.AddValue(LastAuthenticatedEntity);
        hash.AddValue(LastAuthenticatedRegion);
        hash.AddValue(TotalAuthenticatedEntities);
        hash.AddValue(TrackedActionsLastAccessed);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
