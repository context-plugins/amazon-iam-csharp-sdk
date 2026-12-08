using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIam.Core.Extensions;
using AmazonIam.Core.Models;
using AmazonIam.Models.Enums;

namespace AmazonIam.Models;

public record ResourceSpecificResult
{
    /// <summary>
    /// The name of the simulated resource, in Amazon Resource Name (ARN) format.
    /// </summary>
    [JsonPropertyName("EvalResourceName")]
    public required string EvalResourceName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The result of the simulation of the simulated API operation on the resource specified in EvalResourceName.
    /// </summary>
    [JsonPropertyName("EvalResourceDecision")]
    public required EvalResourceDecision EvalResourceDecision
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of the statements in the input policies that determine the result for this part of the simulation. Remember that even if multiple statements allow the operation on the resource, if any statement denies that operation, then the explicit deny overrides any allow. In addition, the deny statement is the only entry included in the result.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MatchedStatements")]
    public IReadOnlyList<Statement>? MatchedStatements { get; init; }

    /// <summary>
    /// A list of context keys that are required by the included input policies but that were not provided by one of the input parameters. This list is used when a list of ARNs is included in the ResourceArns parameter instead of "*". If you do not specify individual resources, by setting ResourceArns to "*" or by not including the ResourceArns parameter, then any missing context values are instead included under the EvaluationResults section. To discover the context keys used by a set of policies, you can call GetContextKeysForCustomPolicy or GetContextKeysForPrincipalPolicy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MissingContextValues")]
    public IReadOnlyList<string>? MissingContextValues { get; init; }

    /// <summary>
    /// Additional details about the results of the evaluation decision on a single resource. This parameter is returned only for cross-account simulations. This parameter explains how each policy type contributes to the resource-specific evaluation decision.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EvalDecisionDetails")]
    public IReadOnlyDictionary<string, EvalDecisionDetails>? EvalDecisionDetails
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PermissionsBoundaryDecisionDetail")]
    public PermissionsBoundaryDecisionDetail? PermissionsBoundaryDecisionDetail { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ResourceSpecificResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EvalResourceName.ValueEquals(other.EvalResourceName)
            && EvalResourceDecision.ValueEquals(other.EvalResourceDecision)
            && MatchedStatements.ValueEquals(other.MatchedStatements)
            && MissingContextValues.ValueEquals(other.MissingContextValues)
            && EvalDecisionDetails.ValueEquals(other.EvalDecisionDetails)
            && PermissionsBoundaryDecisionDetail.ValueEquals(other.PermissionsBoundaryDecisionDetail)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EvalResourceName);
        hash.AddValue(EvalResourceDecision);
        hash.AddValue(MatchedStatements);
        hash.AddValue(MissingContextValues);
        hash.AddValue(EvalDecisionDetails);
        hash.AddValue(PermissionsBoundaryDecisionDetail);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
