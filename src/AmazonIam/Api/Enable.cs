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
using AmazonIam.Requests.Enable;

namespace AmazonIam.Api;

public sealed class Enable
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Enable(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Enable Crl
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CrlDetailResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="EnableCrlError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Enables a certificate revocation list (CRL). When enabled, certificates stored in the CRL are unauthorized to receive session credentials. Required permissions: rolesanywhere:EnableCrl.
    /// </remarks>
    public Task<CrlDetailResponse> EnableCrl(EnableCrlRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAwsIdentityAndAccessManagementCrlApi("/crl/{crlId}/enable"),
            [new TemplateParam("crlId", request.CrlId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<CrlDetailResponse>(),
            EnableCrlError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Enable Crl
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CrlDetailResponse"/> of <see cref="EnableCrlError"/> instance.</returns>
    /// <remarks>
    /// Enables a certificate revocation list (CRL). When enabled, certificates stored in the CRL are unauthorized to receive session credentials. Required permissions: rolesanywhere:EnableCrl.
    /// </remarks>
    public Task<ApiResult<CrlDetailResponse, EnableCrlError>> EnableCrlAsResult(EnableCrlRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAwsIdentityAndAccessManagementCrlApi("/crl/{crlId}/enable"),
            [new TemplateParam("crlId", request.CrlId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<CrlDetailResponse>(),
            EnableCrlError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Enable Profile
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ProfileDetailResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="EnableProfileError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Enables temporary credential requests for a profile. Required permissions: rolesanywhere:EnableProfile.
    /// </remarks>
    public Task<ProfileDetailResponse> EnableProfile(EnableProfileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAwsIdentityAndAccessManagementCrlApi("/profile/{profileId}/enable"),
            [new TemplateParam("profileId", request.ProfileId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<ProfileDetailResponse>(),
            EnableProfileError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Enable Profile
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ProfileDetailResponse"/> of <see cref="EnableProfileError"/> instance.</returns>
    /// <remarks>
    /// Enables temporary credential requests for a profile. Required permissions: rolesanywhere:EnableProfile.
    /// </remarks>
    public Task<ApiResult<ProfileDetailResponse, EnableProfileError>> EnableProfileAsResult(EnableProfileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAwsIdentityAndAccessManagementCrlApi("/profile/{profileId}/enable"),
            [new TemplateParam("profileId", request.ProfileId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<ProfileDetailResponse>(),
            EnableProfileError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Enable Trust Anchor
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="TrustAnchorDetailResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="EnableTrustAnchorError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Enables a trust anchor. When enabled, certificates in the trust anchor chain are authorized for trust validation. Required permissions: rolesanywhere:EnableTrustAnchor.
    /// </remarks>
    public Task<TrustAnchorDetailResponse> EnableTrustAnchor(EnableTrustAnchorRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAwsIdentityAndAccessManagementCrlApi("/trustanchor/{trustAnchorId}/enable"),
            [new TemplateParam("trustAnchorId", request.TrustAnchorId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<TrustAnchorDetailResponse>(),
            EnableTrustAnchorError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Enable Trust Anchor
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="TrustAnchorDetailResponse"/> of <see cref="EnableTrustAnchorError"/> instance.</returns>
    /// <remarks>
    /// Enables a trust anchor. When enabled, certificates in the trust anchor chain are authorized for trust validation. Required permissions: rolesanywhere:EnableTrustAnchor.
    /// </remarks>
    public Task<ApiResult<TrustAnchorDetailResponse, EnableTrustAnchorError>> EnableTrustAnchorAsResult(EnableTrustAnchorRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAwsIdentityAndAccessManagementCrlApi("/trustanchor/{trustAnchorId}/enable"),
            [new TemplateParam("trustAnchorId", request.TrustAnchorId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<TrustAnchorDetailResponse>(),
            EnableTrustAnchorError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
