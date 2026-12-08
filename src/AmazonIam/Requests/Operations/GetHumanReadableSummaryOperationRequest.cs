using AmazonIam.Models;

namespace AmazonIam.Requests.Operations;

/// <summary>
/// The inputs of the GetHumanReadableSummary operation.
/// </summary>
public sealed record GetHumanReadableSummaryOperationRequest
{
    public required ActionGetHumanReadableSummaryRequest Body { get; init; }
}
