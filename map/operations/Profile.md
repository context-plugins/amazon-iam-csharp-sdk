<!-- Generated file — do not edit; regenerated with the SDK. -->

# Profile — operations

Accessor: `client.Profile` · Source: `src/AmazonIam/Api/Profile.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateProfile2

- **Server group**: `DefaultAwsIdentityAndAccessManagementCrlApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateProfile2(CreateProfile2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ProfileDetailResponse`
- **Result**: `Task<ApiResult<ProfileDetailResponse, CreateProfile2Error>> CreateProfile2AsResult(CreateProfile2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateProfile2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateProfile2Request` | `src/AmazonIam/Requests/Profile/CreateProfile2Request.cs` |
| `ProfilesRequest` | `src/AmazonIam/Models/ProfilesRequest.cs` |
| `ProfileDetailResponse` | `src/AmazonIam/Models/ProfileDetailResponse.cs` |
| `CreateProfile2Error` | `src/AmazonIam/Errors/CreateProfile2Error.cs` |
| `ValidationExceptionModel` | `src/AmazonIam/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonIam/Models/AccessDeniedException.cs` |
| `ServiceUnavailableException` | `src/AmazonIam/Models/ServiceUnavailableException.cs` |

### DeleteProfile

- **Server group**: `DefaultAwsIdentityAndAccessManagementCrlApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteProfile(DeleteProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProfileId`
- **Returns**: `ProfileDetailResponse`
- **Result**: `Task<ApiResult<ProfileDetailResponse, DeleteProfileError>> DeleteProfileAsResult(DeleteProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteProfileRequest` | `src/AmazonIam/Requests/Profile/DeleteProfileRequest.cs` |
| `ProfileDetailResponse` | `src/AmazonIam/Models/ProfileDetailResponse.cs` |
| `DeleteProfileError` | `src/AmazonIam/Errors/DeleteProfileError.cs` |
| `AccessDeniedException` | `src/AmazonIam/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIam/Models/ResourceNotFoundException.cs` |
| `ServiceUnavailableException` | `src/AmazonIam/Models/ServiceUnavailableException.cs` |

### GetProfile

- **Server group**: `DefaultAwsIdentityAndAccessManagementCrlApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetProfile(GetProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProfileId`
- **Returns**: `ProfileDetailResponse`
- **Result**: `Task<ApiResult<ProfileDetailResponse, GetProfileError>> GetProfileAsResult(GetProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetProfileRequest` | `src/AmazonIam/Requests/Profile/GetProfileRequest.cs` |
| `ProfileDetailResponse` | `src/AmazonIam/Models/ProfileDetailResponse.cs` |
| `GetProfileError` | `src/AmazonIam/Errors/GetProfileError.cs` |
| `AccessDeniedException` | `src/AmazonIam/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIam/Models/ResourceNotFoundException.cs` |
| `ServiceUnavailableException` | `src/AmazonIam/Models/ServiceUnavailableException.cs` |

### ListProfiles2

- **Server group**: `DefaultAwsIdentityAndAccessManagementCrlApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListProfiles2(ListProfiles2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `pageSize` ← `PageSize`
- **Returns**: `ListProfilesResponse`
- **Result**: `Task<ApiResult<ListProfilesResponse, ListProfiles2Error>> ListProfiles2AsResult(ListProfiles2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListProfiles2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListProfiles2Request` | `src/AmazonIam/Requests/Profile/ListProfiles2Request.cs` |
| `ListProfilesResponse` | `src/AmazonIam/Models/ListProfilesResponse.cs` |
| `ListProfiles2Error` | `src/AmazonIam/Errors/ListProfiles2Error.cs` |
| `ValidationExceptionModel` | `src/AmazonIam/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonIam/Models/AccessDeniedException.cs` |
| `ServiceUnavailableException` | `src/AmazonIam/Models/ServiceUnavailableException.cs` |

### UpdateProfile

- **Server group**: `DefaultAwsIdentityAndAccessManagementCrlApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateProfile(UpdateProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProfileId`
- **Returns**: `ProfileDetailResponse`
- **Result**: `Task<ApiResult<ProfileDetailResponse, UpdateProfileError>> UpdateProfileAsResult(UpdateProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateProfileRequest` | `src/AmazonIam/Requests/Profile/UpdateProfileRequest.cs` |
| `ProfileRequest` | `src/AmazonIam/Models/ProfileRequest.cs` |
| `ProfileDetailResponse` | `src/AmazonIam/Models/ProfileDetailResponse.cs` |
| `UpdateProfileError` | `src/AmazonIam/Errors/UpdateProfileError.cs` |
| `ValidationExceptionModel` | `src/AmazonIam/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonIam/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIam/Models/ResourceNotFoundException.cs` |
| `ServiceUnavailableException` | `src/AmazonIam/Models/ServiceUnavailableException.cs` |

