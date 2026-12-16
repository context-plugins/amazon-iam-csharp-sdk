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
using AmazonIam.Requests.Trustanchor;

namespace AmazonIam.Api;

public sealed class Trustanchor
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Trustanchor(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Trust Anchor
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="TrustAnchorDetailResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateTrustAnchor2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a trust anchor to establish trust between IAM Roles Anywhere and your certificate authority (CA). You can define a trust anchor as a reference to an Private Certificate Authority (Private CA) or by uploading a CA certificate. Your Amazon Web Services workloads can authenticate with the trust anchor using certificates issued by the CA in exchange for temporary Amazon Web Services credentials. Required permissions: rolesanywhere:CreateTrustAnchor.
    /// </remarks>
    public Task<TrustAnchorDetailResponse> CreateTrustAnchor2(CreateTrustAnchor2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAwsIdentityAndAccessManagementCrlApi("/trustanchors"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<TrustAnchorDetailResponse>(),
            CreateTrustAnchor2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Trust Anchor
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="TrustAnchorDetailResponse"/> of <see cref="CreateTrustAnchor2Error"/> instance.</returns>
    /// <remarks>
    /// Creates a trust anchor to establish trust between IAM Roles Anywhere and your certificate authority (CA). You can define a trust anchor as a reference to an Private Certificate Authority (Private CA) or by uploading a CA certificate. Your Amazon Web Services workloads can authenticate with the trust anchor using certificates issued by the CA in exchange for temporary Amazon Web Services credentials. Required permissions: rolesanywhere:CreateTrustAnchor.
    /// </remarks>
    public Task<ApiResult<TrustAnchorDetailResponse, CreateTrustAnchor2Error>> CreateTrustAnchor2AsResult(CreateTrustAnchor2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAwsIdentityAndAccessManagementCrlApi("/trustanchors"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<TrustAnchorDetailResponse>(),
            CreateTrustAnchor2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Trust Anchor
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="TrustAnchorDetailResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteTrustAnchorError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a trust anchor. Required permissions: rolesanywhere:DeleteTrustAnchor.
    /// </remarks>
    public Task<TrustAnchorDetailResponse> DeleteTrustAnchor(DeleteTrustAnchorRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAwsIdentityAndAccessManagementCrlApi("/trustanchor/{trustAnchorId}"),
            [new TemplateParam("trustAnchorId", request.TrustAnchorId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<TrustAnchorDetailResponse>(),
            DeleteTrustAnchorError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Trust Anchor
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="TrustAnchorDetailResponse"/> of <see cref="DeleteTrustAnchorError"/> instance.</returns>
    /// <remarks>
    /// Deletes a trust anchor. Required permissions: rolesanywhere:DeleteTrustAnchor.
    /// </remarks>
    public Task<ApiResult<TrustAnchorDetailResponse, DeleteTrustAnchorError>> DeleteTrustAnchorAsResult(DeleteTrustAnchorRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAwsIdentityAndAccessManagementCrlApi("/trustanchor/{trustAnchorId}"),
            [new TemplateParam("trustAnchorId", request.TrustAnchorId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<TrustAnchorDetailResponse>(),
            DeleteTrustAnchorError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Trust Anchor
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="TrustAnchorDetailResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetTrustAnchorError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets a trust anchor. Required permissions: rolesanywhere:GetTrustAnchor.
    /// </remarks>
    public Task<TrustAnchorDetailResponse> GetTrustAnchor(GetTrustAnchorRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAwsIdentityAndAccessManagementCrlApi("/trustanchor/{trustAnchorId}"),
            [new TemplateParam("trustAnchorId", request.TrustAnchorId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<TrustAnchorDetailResponse>(),
            GetTrustAnchorError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Trust Anchor
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="TrustAnchorDetailResponse"/> of <see cref="GetTrustAnchorError"/> instance.</returns>
    /// <remarks>
    /// Gets a trust anchor. Required permissions: rolesanywhere:GetTrustAnchor.
    /// </remarks>
    public Task<ApiResult<TrustAnchorDetailResponse, GetTrustAnchorError>> GetTrustAnchorAsResult(GetTrustAnchorRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAwsIdentityAndAccessManagementCrlApi("/trustanchor/{trustAnchorId}"),
            [new TemplateParam("trustAnchorId", request.TrustAnchorId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<TrustAnchorDetailResponse>(),
            GetTrustAnchorError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Trust Anchors
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListTrustAnchorsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListTrustAnchors2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the trust anchors in the authenticated account and Amazon Web Services Region. Required permissions: rolesanywhere:ListTrustAnchors.
    /// </remarks>
    public Task<ListTrustAnchorsResponse> ListTrustAnchors2(ListTrustAnchors2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAwsIdentityAndAccessManagementCrlApi("/trustanchors"),
            [],
            [new Param("nextToken", request.NextToken), new Param("pageSize", request.PageSize)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListTrustAnchorsResponse>(),
            ListTrustAnchors2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Trust Anchors
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListTrustAnchorsResponse"/> of <see cref="ListTrustAnchors2Error"/> instance.</returns>
    /// <remarks>
    /// Lists the trust anchors in the authenticated account and Amazon Web Services Region. Required permissions: rolesanywhere:ListTrustAnchors.
    /// </remarks>
    public Task<ApiResult<ListTrustAnchorsResponse, ListTrustAnchors2Error>> ListTrustAnchors2AsResult(ListTrustAnchors2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAwsIdentityAndAccessManagementCrlApi("/trustanchors"),
            [],
            [new Param("nextToken", request.NextToken), new Param("pageSize", request.PageSize)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListTrustAnchorsResponse>(),
            ListTrustAnchors2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Trust Anchor
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="TrustAnchorDetailResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateTrustAnchorError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates a trust anchor. You establish trust between IAM Roles Anywhere and your certificate authority (CA) by configuring a trust anchor. You can define a trust anchor as a reference to an Private Certificate Authority (Private CA) or by uploading a CA certificate. Your Amazon Web Services workloads can authenticate with the trust anchor using certificates issued by the CA in exchange for temporary Amazon Web Services credentials. Required permissions: rolesanywhere:UpdateTrustAnchor.
    /// </remarks>
    public Task<TrustAnchorDetailResponse> UpdateTrustAnchor(UpdateTrustAnchorRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAwsIdentityAndAccessManagementCrlApi("/trustanchor/{trustAnchorId}"),
            [new TemplateParam("trustAnchorId", request.TrustAnchorId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<TrustAnchorDetailResponse>(),
            UpdateTrustAnchorError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Trust Anchor
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="TrustAnchorDetailResponse"/> of <see cref="UpdateTrustAnchorError"/> instance.</returns>
    /// <remarks>
    /// Updates a trust anchor. You establish trust between IAM Roles Anywhere and your certificate authority (CA) by configuring a trust anchor. You can define a trust anchor as a reference to an Private Certificate Authority (Private CA) or by uploading a CA certificate. Your Amazon Web Services workloads can authenticate with the trust anchor using certificates issued by the CA in exchange for temporary Amazon Web Services credentials. Required permissions: rolesanywhere:UpdateTrustAnchor.
    /// </remarks>
    public Task<ApiResult<TrustAnchorDetailResponse, UpdateTrustAnchorError>> UpdateTrustAnchorAsResult(UpdateTrustAnchorRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAwsIdentityAndAccessManagementCrlApi("/trustanchor/{trustAnchorId}"),
            [new TemplateParam("trustAnchorId", request.TrustAnchorId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<TrustAnchorDetailResponse>(),
            UpdateTrustAnchorError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
