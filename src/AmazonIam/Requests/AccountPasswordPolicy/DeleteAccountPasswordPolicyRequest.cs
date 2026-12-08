using AmazonIam.Models;

namespace AmazonIam.Requests.AccountPasswordPolicy;

/// <summary>
/// The inputs of the DeleteAccountPasswordPolicy operation.
/// </summary>
public sealed record DeleteAccountPasswordPolicyRequest
{
    public required ActionDeleteAccountPasswordPolicyRequest Body { get; init; }
}
