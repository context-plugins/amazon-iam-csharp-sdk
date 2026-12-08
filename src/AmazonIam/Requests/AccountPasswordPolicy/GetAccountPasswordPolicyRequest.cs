using AmazonIam.Models;

namespace AmazonIam.Requests.AccountPasswordPolicy;

/// <summary>
/// The inputs of the GetAccountPasswordPolicy operation.
/// </summary>
public sealed record GetAccountPasswordPolicyRequest
{
    public required ActionGetAccountPasswordPolicyRequest Body { get; init; }
}
