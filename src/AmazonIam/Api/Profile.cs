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
using AmazonIam.Requests.Profile;

namespace AmazonIam.Api;

public sealed class Profile
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Profile(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Profile
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ProfileDetailResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateProfile2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a profile, a list of the roles that Roles Anywhere service is trusted to assume. You use profiles to intersect permissions with IAM managed policies. Required permissions: rolesanywhere:CreateProfile.
    /// </remarks>
    public Task<ProfileDetailResponse> CreateProfile2(CreateProfile2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAwsIdentityAndAccessManagementCrlApi("/profiles"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ProfileDetailResponse>(),
            CreateProfile2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Profile
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ProfileDetailResponse"/> of <see cref="CreateProfile2Error"/> instance.</returns>
    /// <remarks>
    /// Creates a profile, a list of the roles that Roles Anywhere service is trusted to assume. You use profiles to intersect permissions with IAM managed policies. Required permissions: rolesanywhere:CreateProfile.
    /// </remarks>
    public Task<ApiResult<ProfileDetailResponse, CreateProfile2Error>> CreateProfile2AsResult(CreateProfile2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAwsIdentityAndAccessManagementCrlApi("/profiles"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ProfileDetailResponse>(),
            CreateProfile2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Profile
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ProfileDetailResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteProfileError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a profile. Required permissions: rolesanywhere:DeleteProfile.
    /// </remarks>
    public Task<ProfileDetailResponse> DeleteProfile(DeleteProfileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAwsIdentityAndAccessManagementCrlApi("/profile/{profileId}"),
            [new TemplateParam("profileId", request.ProfileId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<ProfileDetailResponse>(),
            DeleteProfileError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Profile
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ProfileDetailResponse"/> of <see cref="DeleteProfileError"/> instance.</returns>
    /// <remarks>
    /// Deletes a profile. Required permissions: rolesanywhere:DeleteProfile.
    /// </remarks>
    public Task<ApiResult<ProfileDetailResponse, DeleteProfileError>> DeleteProfileAsResult(DeleteProfileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAwsIdentityAndAccessManagementCrlApi("/profile/{profileId}"),
            [new TemplateParam("profileId", request.ProfileId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<ProfileDetailResponse>(),
            DeleteProfileError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Profile
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ProfileDetailResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetProfileError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets a profile. Required permissions: rolesanywhere:GetProfile.
    /// </remarks>
    public Task<ProfileDetailResponse> GetProfile(GetProfileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAwsIdentityAndAccessManagementCrlApi("/profile/{profileId}"),
            [new TemplateParam("profileId", request.ProfileId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ProfileDetailResponse>(),
            GetProfileError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Profile
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ProfileDetailResponse"/> of <see cref="GetProfileError"/> instance.</returns>
    /// <remarks>
    /// Gets a profile. Required permissions: rolesanywhere:GetProfile.
    /// </remarks>
    public Task<ApiResult<ProfileDetailResponse, GetProfileError>> GetProfileAsResult(GetProfileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAwsIdentityAndAccessManagementCrlApi("/profile/{profileId}"),
            [new TemplateParam("profileId", request.ProfileId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ProfileDetailResponse>(),
            GetProfileError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Profiles
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListProfilesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListProfiles2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all profiles in the authenticated account and Amazon Web Services Region. Required permissions: rolesanywhere:ListProfiles.
    /// </remarks>
    public Task<ListProfilesResponse> ListProfiles2(ListProfiles2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAwsIdentityAndAccessManagementCrlApi("/profiles"),
            [],
            [new Param("nextToken", request.NextToken), new Param("pageSize", request.PageSize)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListProfilesResponse>(),
            ListProfiles2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Profiles
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListProfilesResponse"/> of <see cref="ListProfiles2Error"/> instance.</returns>
    /// <remarks>
    /// Lists all profiles in the authenticated account and Amazon Web Services Region. Required permissions: rolesanywhere:ListProfiles.
    /// </remarks>
    public Task<ApiResult<ListProfilesResponse, ListProfiles2Error>> ListProfiles2AsResult(ListProfiles2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAwsIdentityAndAccessManagementCrlApi("/profiles"),
            [],
            [new Param("nextToken", request.NextToken), new Param("pageSize", request.PageSize)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListProfilesResponse>(),
            ListProfiles2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Profile
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ProfileDetailResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateProfileError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates a profile, a list of the roles that IAM Roles Anywhere service is trusted to assume. You use profiles to intersect permissions with IAM managed policies. Required permissions: rolesanywhere:UpdateProfile.
    /// </remarks>
    public Task<ProfileDetailResponse> UpdateProfile(UpdateProfileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAwsIdentityAndAccessManagementCrlApi("/profile/{profileId}"),
            [new TemplateParam("profileId", request.ProfileId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ProfileDetailResponse>(),
            UpdateProfileError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Profile
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ProfileDetailResponse"/> of <see cref="UpdateProfileError"/> instance.</returns>
    /// <remarks>
    /// Updates a profile, a list of the roles that IAM Roles Anywhere service is trusted to assume. You use profiles to intersect permissions with IAM managed policies. Required permissions: rolesanywhere:UpdateProfile.
    /// </remarks>
    public Task<ApiResult<ProfileDetailResponse, UpdateProfileError>> UpdateProfileAsResult(UpdateProfileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAwsIdentityAndAccessManagementCrlApi("/profile/{profileId}"),
            [new TemplateParam("profileId", request.ProfileId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ProfileDetailResponse>(),
            UpdateProfileError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
