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
using AmazonIam.Requests.Crl;

namespace AmazonIam.Api;

public sealed class Crl
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Crl(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Delete Crl
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CrlDetailResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteCrlError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a certificate revocation list (CRL). Required permissions: rolesanywhere:DeleteCrl.
    /// </remarks>
    public Task<CrlDetailResponse> DeleteCrl(DeleteCrlRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAwsIdentityAndAccessManagementCrlApi("/crl/{crlId}"),
            [new TemplateParam("crlId", request.CrlId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<CrlDetailResponse>(),
            DeleteCrlError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Crl
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CrlDetailResponse"/> of <see cref="DeleteCrlError"/> instance.</returns>
    /// <remarks>
    /// Deletes a certificate revocation list (CRL). Required permissions: rolesanywhere:DeleteCrl.
    /// </remarks>
    public Task<ApiResult<CrlDetailResponse, DeleteCrlError>> DeleteCrlAsResult(DeleteCrlRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAwsIdentityAndAccessManagementCrlApi("/crl/{crlId}"),
            [new TemplateParam("crlId", request.CrlId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<CrlDetailResponse>(),
            DeleteCrlError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Crl
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CrlDetailResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetCrlError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets a certificate revocation list (CRL). Required permissions: rolesanywhere:GetCrl.
    /// </remarks>
    public Task<CrlDetailResponse> GetCrl(GetCrlRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAwsIdentityAndAccessManagementCrlApi("/crl/{crlId}"),
            [new TemplateParam("crlId", request.CrlId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<CrlDetailResponse>(),
            GetCrlError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Crl
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CrlDetailResponse"/> of <see cref="GetCrlError"/> instance.</returns>
    /// <remarks>
    /// Gets a certificate revocation list (CRL). Required permissions: rolesanywhere:GetCrl.
    /// </remarks>
    public Task<ApiResult<CrlDetailResponse, GetCrlError>> GetCrlAsResult(GetCrlRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAwsIdentityAndAccessManagementCrlApi("/crl/{crlId}"),
            [new TemplateParam("crlId", request.CrlId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<CrlDetailResponse>(),
            GetCrlError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Import Crl
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CrlDetailResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ImportCrlError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Imports the certificate revocation list (CRL). A CRL is a list of certificates that have been revoked by the issuing certificate Authority (CA).In order to be properly imported, a CRL must be in PEM format. IAM Roles Anywhere validates against the CRL before issuing credentials. Required permissions: rolesanywhere:ImportCrl.
    /// </remarks>
    public Task<CrlDetailResponse> ImportCrl(ImportCrlRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAwsIdentityAndAccessManagementCrlApi("/crls"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CrlDetailResponse>(),
            ImportCrlError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Import Crl
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CrlDetailResponse"/> of <see cref="ImportCrlError"/> instance.</returns>
    /// <remarks>
    /// Imports the certificate revocation list (CRL). A CRL is a list of certificates that have been revoked by the issuing certificate Authority (CA).In order to be properly imported, a CRL must be in PEM format. IAM Roles Anywhere validates against the CRL before issuing credentials. Required permissions: rolesanywhere:ImportCrl.
    /// </remarks>
    public Task<ApiResult<CrlDetailResponse, ImportCrlError>> ImportCrlAsResult(ImportCrlRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAwsIdentityAndAccessManagementCrlApi("/crls"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CrlDetailResponse>(),
            ImportCrlError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Crls
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListCrlsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListCrlsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all certificate revocation lists (CRL) in the authenticated account and Amazon Web Services Region. Required permissions: rolesanywhere:ListCrls.
    /// </remarks>
    public Task<ListCrlsResponse> ListCrls(ListCrlsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAwsIdentityAndAccessManagementCrlApi("/crls"),
            [],
            [new Param("nextToken", request.NextToken), new Param("pageSize", request.PageSize)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListCrlsResponse>(),
            ListCrlsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Crls
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListCrlsResponse"/> of <see cref="ListCrlsError"/> instance.</returns>
    /// <remarks>
    /// Lists all certificate revocation lists (CRL) in the authenticated account and Amazon Web Services Region. Required permissions: rolesanywhere:ListCrls.
    /// </remarks>
    public Task<ApiResult<ListCrlsResponse, ListCrlsError>> ListCrlsAsResult(ListCrlsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAwsIdentityAndAccessManagementCrlApi("/crls"),
            [],
            [new Param("nextToken", request.NextToken), new Param("pageSize", request.PageSize)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListCrlsResponse>(),
            ListCrlsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Crl
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CrlDetailResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateCrlError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the certificate revocation list (CRL). A CRL is a list of certificates that have been revoked by the issuing certificate authority (CA). IAM Roles Anywhere validates against the CRL before issuing credentials. Required permissions: rolesanywhere:UpdateCrl.
    /// </remarks>
    public Task<CrlDetailResponse> UpdateCrl(UpdateCrlRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAwsIdentityAndAccessManagementCrlApi("/crl/{crlId}"),
            [new TemplateParam("crlId", request.CrlId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CrlDetailResponse>(),
            UpdateCrlError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Crl
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CrlDetailResponse"/> of <see cref="UpdateCrlError"/> instance.</returns>
    /// <remarks>
    /// Updates the certificate revocation list (CRL). A CRL is a list of certificates that have been revoked by the issuing certificate authority (CA). IAM Roles Anywhere validates against the CRL before issuing credentials. Required permissions: rolesanywhere:UpdateCrl.
    /// </remarks>
    public Task<ApiResult<CrlDetailResponse, UpdateCrlError>> UpdateCrlAsResult(UpdateCrlRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAwsIdentityAndAccessManagementCrlApi("/crl/{crlId}"),
            [new TemplateParam("crlId", request.CrlId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CrlDetailResponse>(),
            UpdateCrlError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
