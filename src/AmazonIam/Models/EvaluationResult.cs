using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIam.Core.Extensions;
using AmazonIam.Core.Models;
using AmazonIam.Models.Enums;

namespace AmazonIam.Models;

public record EvaluationResult
{
    /// <summary>
    /// The name of the API operation tested on the indicated resource.
    /// </summary>
    [JsonPropertyName("EvalActionName")]
    public required string EvalActionName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN template for the simulated resource type (for example, arn:${Partition}:s3:::${BucketName}/${KeyName}), or * if no ARN format is defined for the action. This is not a specific customer-provided resource ARN. To find the decision for a specific resource, use ResourceSpecificResults. If you previously relied on EvalResourceName to identify which specific resource a result applies to, you must now use the EvalResourceName field within individual entries in ResourceSpecificResults instead.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EvalResourceName")]
    public string? EvalResourceName { get; init; }

    /// <summary>
    /// The result of the simulation.
    /// </summary>
    [JsonPropertyName("EvalDecision")]
    public required EvalDecision EvalDecision
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of the statements in the input policies that determine the result for this scenario. Remember that even if multiple statements allow the operation on the resource, if only one statement denies that operation, then the explicit deny overrides any allow. In addition, the deny statement is the only entry included in the result. In the top-level result, this field contains the union of matched statements across all requested resources. Only statements that contributed to the reported decision are included. For per-resource matched statements, see ResourceSpecificResults. This field doesn't
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MatchedStatements")]
    public IReadOnlyList<Statement>? MatchedStatements { get; init; }

    /// <summary>
    /// A list of context keys that are required by the included input policies but that were not provided by one of the input parameters. This list is used when the resource in a simulation is "*", either explicitly, or when the ResourceArns parameter blank. If you include a list of resources, then any missing context values are instead included under the ResourceSpecificResults section. To discover the context keys used by a set of policies, you can call GetContextKeysForCustomPolicy or GetContextKeysForPrincipalPolicy. In the top-level result, this field contains the deduplicated set of missing con
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MissingContextValues")]
    public IReadOnlyList<string>? MissingContextValues { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OrganizationsDecisionDetail")]
    public OrganizationsDecisionDetail? OrganizationsDecisionDetail { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PermissionsBoundaryDecisionDetail")]
    public PermissionsBoundaryDecisionDetail? PermissionsBoundaryDecisionDetail { get; init; }

    /// <summary>
    /// Additional details about the results of the cross-account evaluation decision. This parameter is populated for only cross-account simulations. It contains a brief summary of how each policy type contributes to the final evaluation decision. In the top-level result, this map reports the most restrictive decision per policy type across all requested resources. If the simulation evaluates policies within the same account and includes a resource ARN, then the parameter is present but the response is empty. If the simulation evaluates policies within the same account and specifies all resources (*)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EvalDecisionDetails")]
    public IReadOnlyDictionary<string, EvalDecisionDetails>? EvalDecisionDetails
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The individual results of the simulation of the API operation specified in EvalActionName on each resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceSpecificResults")]
    public IReadOnlyList<ResourceSpecificResult>? ResourceSpecificResults { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EvaluationResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EvalActionName.ValueEquals(other.EvalActionName)
            && EvalResourceName.ValueEquals(other.EvalResourceName)
            && EvalDecision.ValueEquals(other.EvalDecision)
            && MatchedStatements.ValueEquals(other.MatchedStatements)
            && MissingContextValues.ValueEquals(other.MissingContextValues)
            && OrganizationsDecisionDetail.ValueEquals(other.OrganizationsDecisionDetail)
            && PermissionsBoundaryDecisionDetail.ValueEquals(other.PermissionsBoundaryDecisionDetail)
            && EvalDecisionDetails.ValueEquals(other.EvalDecisionDetails)
            && ResourceSpecificResults.ValueEquals(other.ResourceSpecificResults)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EvalActionName);
        hash.AddValue(EvalResourceName);
        hash.AddValue(EvalDecision);
        hash.AddValue(MatchedStatements);
        hash.AddValue(MissingContextValues);
        hash.AddValue(OrganizationsDecisionDetail);
        hash.AddValue(PermissionsBoundaryDecisionDetail);
        hash.AddValue(EvalDecisionDetails);
        hash.AddValue(ResourceSpecificResults);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
