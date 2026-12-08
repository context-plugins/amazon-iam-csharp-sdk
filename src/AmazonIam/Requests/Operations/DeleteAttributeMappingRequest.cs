using System.Collections.Generic;

namespace AmazonIam.Requests.Operations;

/// <summary>
/// The inputs of the DeleteAttributeMapping operation.
/// </summary>
public sealed record DeleteAttributeMappingRequest
{
    /// <summary>
    /// The unique identifier of the profile.
    /// </summary>
    public required string ProfileId { get; init; }

    /// <summary>
    /// Fields (x509Subject, x509Issuer and x509SAN) within X.509 certificates.
    /// </summary>
    public required string CertificateField { get; init; }

    /// <summary>
    /// A list of specifiers of a certificate field; for example, CN, OU, UID from a Subject.
    /// </summary>
    public IReadOnlyList<string>? Specifiers { get; init; }
}
