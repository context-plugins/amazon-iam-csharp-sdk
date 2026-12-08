using AmazonIam.Models;

namespace AmazonIam.Requests.Operations;

/// <summary>
/// The inputs of the ListServerCertificateTags operation.
/// </summary>
public sealed record ListServerCertificateTagsOperationRequest
{
    public required ActionListServerCertificateTagsRequest Body { get; init; }
}
