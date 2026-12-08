using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIam.Core.Extensions;
using AmazonIam.Core.Models;
using AmazonIam.Models.Enums;

namespace AmazonIam.Models;

public record DelegationRequest
{
    /// <summary>
    /// The unique identifier for the delegation request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DelegationRequestId")]
    public string? DelegationRequestId { get; init; }

    /// <summary>
    /// Amazon Web Services account ID of the owner of the delegation request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OwnerAccountId")]
    public string? OwnerAccountId { get; init; }

    /// <summary>
    /// Description of the delegation request. This is a message that is provided by the Amazon Web Services partner that filed the delegation request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// A custom message that is added to the delegation request by the partner. This element is different from the Description element such that this is a request specific message injected by the partner. The Description is typically a generic explanation of what the delegation request is targeted to do.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RequestMessage")]
    public string? RequestMessage { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Permissions")]
    public DelegationPermission? Permissions { get; init; }

    /// <summary>
    /// JSON content of the associated permission policy of this delegation request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PermissionPolicy")]
    public string? PermissionPolicy { get; init; }

    /// <summary>
    /// If the PermissionPolicy includes role creation permissions, this element will include the list of permissions boundary policies associated with the role creation. See Permissions boundaries for IAM entities for more details about IAM permission boundaries.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RolePermissionRestrictionArns")]
    public IReadOnlyList<string>? RolePermissionRestrictionArns { get; init; }

    /// <summary>
    /// ARN of the owner of this delegation request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OwnerId")]
    public string? OwnerId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApproverId")]
    public string? ApproverId { get; init; }

    /// <summary>
    /// The state of this delegation request. See the Understanding the Request Lifecycle for an explanation of how these states are transitioned.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public State? State { get; init; }

    /// <summary>
    /// The expiry time of this delegation request See the Understanding the Request Lifecycle for details on the life time of a delegation request at each state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExpirationTime")]
    public DateTimeOffset? ExpirationTime { get; init; }

    /// <summary>
    /// Identity of the requestor of this delegation request. This will be an Amazon Web Services account ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RequestorId")]
    public string? RequestorId { get; init; }

    /// <summary>
    /// A friendly name of the requestor.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RequestorName")]
    public string? RequestorName { get; init; }

    /// <summary>
    /// Creation date (timestamp) of this delegation request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreateDate")]
    public DateTimeOffset? CreateDate { get; init; }

    /// <summary>
    /// The life-time of the requested session credential.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SessionDuration")]
    public int? SessionDuration { get; init; }

    /// <summary>
    /// A URL to be redirected to once the delegation request is approved. Partners provide this URL when creating the delegation request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RedirectUrl")]
    public string? RedirectUrl { get; init; }

    /// <summary>
    /// Notes added to this delegation request, if this request was updated via the UpdateDelegationRequest API.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Notes")]
    public string? Notes { get; init; }

    /// <summary>
    /// Reasons for rejecting this delegation request, if this request was rejected. See also RejectDelegationRequest API documentation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RejectionReason")]
    public string? RejectionReason { get; init; }

    /// <summary>
    /// A flag indicating whether the SendDelegationToken must be called by the owner of this delegation request. This is set by the requesting partner.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OnlySendByOwner")]
    public bool? OnlySendByOwner { get; init; }

    /// <summary>
    /// Last updated timestamp of the request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpdatedTime")]
    public DateTimeOffset? UpdatedTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DelegationRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DelegationRequestId.ValueEquals(other.DelegationRequestId)
            && OwnerAccountId.ValueEquals(other.OwnerAccountId)
            && Description.ValueEquals(other.Description)
            && RequestMessage.ValueEquals(other.RequestMessage)
            && Permissions.ValueEquals(other.Permissions)
            && PermissionPolicy.ValueEquals(other.PermissionPolicy)
            && RolePermissionRestrictionArns.ValueEquals(other.RolePermissionRestrictionArns)
            && OwnerId.ValueEquals(other.OwnerId)
            && ApproverId.ValueEquals(other.ApproverId)
            && State.ValueEquals(other.State)
            && ExpirationTime.ValueEquals(other.ExpirationTime)
            && RequestorId.ValueEquals(other.RequestorId)
            && RequestorName.ValueEquals(other.RequestorName)
            && CreateDate.ValueEquals(other.CreateDate)
            && SessionDuration.ValueEquals(other.SessionDuration)
            && RedirectUrl.ValueEquals(other.RedirectUrl)
            && Notes.ValueEquals(other.Notes)
            && RejectionReason.ValueEquals(other.RejectionReason)
            && OnlySendByOwner.ValueEquals(other.OnlySendByOwner)
            && UpdatedTime.ValueEquals(other.UpdatedTime)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DelegationRequestId);
        hash.AddValue(OwnerAccountId);
        hash.AddValue(Description);
        hash.AddValue(RequestMessage);
        hash.AddValue(Permissions);
        hash.AddValue(PermissionPolicy);
        hash.AddValue(RolePermissionRestrictionArns);
        hash.AddValue(OwnerId);
        hash.AddValue(ApproverId);
        hash.AddValue(State);
        hash.AddValue(ExpirationTime);
        hash.AddValue(RequestorId);
        hash.AddValue(RequestorName);
        hash.AddValue(CreateDate);
        hash.AddValue(SessionDuration);
        hash.AddValue(RedirectUrl);
        hash.AddValue(Notes);
        hash.AddValue(RejectionReason);
        hash.AddValue(OnlySendByOwner);
        hash.AddValue(UpdatedTime);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
