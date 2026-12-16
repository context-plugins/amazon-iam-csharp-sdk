using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AmazonIam.Core;
using AmazonIam.Core.Exceptions;
using AmazonIam.Core.Models;
using AmazonIam.Core.Request;
using AmazonIam.Core.Response;
using AmazonIam.Errors;
using AmazonIam.Models;
using AmazonIam.Requests.Disable;

namespace AmazonIam.Api;

public sealed class Disable
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Disable(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Disable Crl
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CrlDetailResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DisableCrlError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Disables a certificate revocation list (CRL). Required permissions: rolesanywhere:DisableCrl.
    /// </remarks>
    public Task<CrlDetailResponse> DisableCrl(DisableCrlRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAwsIdentityAndAccessManagementCrlApi("/crl/{crlId}/disable"),
            [new TemplateParam("crlId", request.CrlId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<CrlDetailResponse>(),
            DisableCrlError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Disable Crl
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CrlDetailResponse"/> of <see cref="DisableCrlError"/> instance.</returns>
    /// <remarks>
    /// Disables a certificate revocation list (CRL). Required permissions: rolesanywhere:DisableCrl.
    /// </remarks>
    public Task<ApiResult<CrlDetailResponse, DisableCrlError>> DisableCrlAsResult(DisableCrlRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAwsIdentityAndAccessManagementCrlApi("/crl/{crlId}/disable"),
            [new TemplateParam("crlId", request.CrlId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<CrlDetailResponse>(),
            DisableCrlError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Disable Profile
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ProfileDetailResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DisableProfileError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Disables a profile. When disabled, temporary credential requests with this profile fail. Required permissions: rolesanywhere:DisableProfile.
    /// </remarks>
    public Task<ProfileDetailResponse> DisableProfile(DisableProfileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAwsIdentityAndAccessManagementCrlApi("/profile/{profileId}/disable"),
            [new TemplateParam("profileId", request.ProfileId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<ProfileDetailResponse>(),
            DisableProfileError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Disable Profile
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ProfileDetailResponse"/> of <see cref="DisableProfileError"/> instance.</returns>
    /// <remarks>
    /// Disables a profile. When disabled, temporary credential requests with this profile fail. Required permissions: rolesanywhere:DisableProfile.
    /// </remarks>
    public Task<ApiResult<ProfileDetailResponse, DisableProfileError>> DisableProfileAsResult(DisableProfileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAwsIdentityAndAccessManagementCrlApi("/profile/{profileId}/disable"),
            [new TemplateParam("profileId", request.ProfileId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<ProfileDetailResponse>(),
            DisableProfileError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Disable Trust Anchor
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="TrustAnchorDetailResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DisableTrustAnchorError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Disables a trust anchor. When disabled, temporary credential requests specifying this trust anchor are unauthorized. Required permissions: rolesanywhere:DisableTrustAnchor.
    /// </remarks>
    public Task<TrustAnchorDetailResponse> DisableTrustAnchor(DisableTrustAnchorRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAwsIdentityAndAccessManagementCrlApi("/trustanchor/{trustAnchorId}/disable"),
            [new TemplateParam("trustAnchorId", request.TrustAnchorId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<TrustAnchorDetailResponse>(),
            DisableTrustAnchorError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Disable Trust Anchor
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="TrustAnchorDetailResponse"/> of <see cref="DisableTrustAnchorError"/> instance.</returns>
    /// <remarks>
    /// Disables a trust anchor. When disabled, temporary credential requests specifying this trust anchor are unauthorized. Required permissions: rolesanywhere:DisableTrustAnchor.
    /// </remarks>
    public Task<ApiResult<TrustAnchorDetailResponse, DisableTrustAnchorError>> DisableTrustAnchorAsResult(DisableTrustAnchorRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAwsIdentityAndAccessManagementCrlApi("/trustanchor/{trustAnchorId}/disable"),
            [new TemplateParam("trustAnchorId", request.TrustAnchorId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<TrustAnchorDetailResponse>(),
            DisableTrustAnchorError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
