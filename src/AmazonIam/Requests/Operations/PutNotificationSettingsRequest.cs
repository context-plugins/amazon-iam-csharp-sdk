using AmazonIam.Models;

namespace AmazonIam.Requests.Operations;

/// <summary>
/// The inputs of the PutNotificationSettings operation.
/// </summary>
public sealed record PutNotificationSettingsRequest
{
    public PutNotificationsSettingsRequest? Body { get; init; }
}
