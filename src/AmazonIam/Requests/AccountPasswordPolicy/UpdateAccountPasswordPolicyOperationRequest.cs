using AmazonIam.Models;

namespace AmazonIam.Requests.AccountPasswordPolicy;

/// <summary>
/// The inputs of the UpdateAccountPasswordPolicy operation.
/// </summary>
public sealed record UpdateAccountPasswordPolicyOperationRequest
{
    public required ActionUpdateAccountPasswordPolicyRequest Body { get; init; }
}
