using AmazonIam.Models;

namespace AmazonIam.Requests.Operations;

/// <summary>
/// The inputs of the ResetNotificationSettings operation.
/// </summary>
public sealed record ResetNotificationSettingsRequest
{
    public ResetNotificationsSettingsRequest? Body { get; init; }
}
