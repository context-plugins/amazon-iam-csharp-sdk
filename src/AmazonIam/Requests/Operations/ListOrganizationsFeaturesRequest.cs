using AmazonIam.Models;

namespace AmazonIam.Requests.Operations;

/// <summary>
/// The inputs of the ListOrganizationsFeatures operation.
/// </summary>
public sealed record ListOrganizationsFeaturesRequest
{
    public required ActionListOrganizationsFeaturesRequest Body { get; init; }
}
