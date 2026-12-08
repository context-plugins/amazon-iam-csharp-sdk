using AmazonIam.Models;

namespace AmazonIam.Requests.Operations;

/// <summary>
/// The inputs of the GetAccountSummary operation.
/// </summary>
public sealed record GetAccountSummaryRequest
{
    public required ActionGetAccountSummaryRequest Body { get; init; }
}
