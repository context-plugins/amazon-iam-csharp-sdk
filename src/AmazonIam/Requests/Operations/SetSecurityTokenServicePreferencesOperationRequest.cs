using AmazonIam.Models;

namespace AmazonIam.Requests.Operations;

/// <summary>
/// The inputs of the SetSecurityTokenServicePreferences operation.
/// </summary>
public sealed record SetSecurityTokenServicePreferencesOperationRequest
{
    public required ActionSetSecurityTokenServicePreferencesRequest Body { get; init; }
}
