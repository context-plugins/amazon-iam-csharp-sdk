namespace AmazonIam.Requests.Operations;

/// <summary>
/// The inputs of the GetSubject operation.
/// </summary>
public sealed record GetSubjectRequest
{
    /// <summary>
    /// The unique identifier of the subject.
    /// </summary>
    public required string SubjectId { get; init; }
}
