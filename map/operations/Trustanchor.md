<!-- Generated file — do not edit; regenerated with the SDK. -->

# Trustanchor — operations

Accessor: `client.Trustanchor` · Source: `src/AmazonIam/Api/Trustanchor.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateTrustAnchor2

- **Server group**: `DefaultAwsIdentityAndAccessManagementCrlApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateTrustAnchor2(CreateTrustAnchor2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `TrustAnchorDetailResponse`
- **Result**: `Task<ApiResult<TrustAnchorDetailResponse, CreateTrustAnchor2Error>> CreateTrustAnchor2AsResult(CreateTrustAnchor2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateTrustAnchor2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateTrustAnchor2Request` | `src/AmazonIam/Requests/Trustanchor/CreateTrustAnchor2Request.cs` |
| `TrustanchorsRequest` | `src/AmazonIam/Models/TrustanchorsRequest.cs` |
| `TrustAnchorDetailResponse` | `src/AmazonIam/Models/TrustAnchorDetailResponse.cs` |
| `CreateTrustAnchor2Error` | `src/AmazonIam/Errors/CreateTrustAnchor2Error.cs` |
| `ValidationExceptionModel` | `src/AmazonIam/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonIam/Models/AccessDeniedException.cs` |
| `ServiceUnavailableException` | `src/AmazonIam/Models/ServiceUnavailableException.cs` |

### DeleteTrustAnchor

- **Server group**: `DefaultAwsIdentityAndAccessManagementCrlApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteTrustAnchor(DeleteTrustAnchorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TrustAnchorId`
- **Returns**: `TrustAnchorDetailResponse`
- **Result**: `Task<ApiResult<TrustAnchorDetailResponse, DeleteTrustAnchorError>> DeleteTrustAnchorAsResult(DeleteTrustAnchorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteTrustAnchorError>` — **Case A (typed)**
- **Error accessors**: `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteTrustAnchorRequest` | `src/AmazonIam/Requests/Trustanchor/DeleteTrustAnchorRequest.cs` |
| `TrustAnchorDetailResponse` | `src/AmazonIam/Models/TrustAnchorDetailResponse.cs` |
| `DeleteTrustAnchorError` | `src/AmazonIam/Errors/DeleteTrustAnchorError.cs` |
| `AccessDeniedException` | `src/AmazonIam/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIam/Models/ResourceNotFoundException.cs` |
| `ServiceUnavailableException` | `src/AmazonIam/Models/ServiceUnavailableException.cs` |

### GetTrustAnchor

- **Server group**: `DefaultAwsIdentityAndAccessManagementCrlApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetTrustAnchor(GetTrustAnchorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TrustAnchorId`
- **Returns**: `TrustAnchorDetailResponse`
- **Result**: `Task<ApiResult<TrustAnchorDetailResponse, GetTrustAnchorError>> GetTrustAnchorAsResult(GetTrustAnchorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetTrustAnchorError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetTrustAnchorRequest` | `src/AmazonIam/Requests/Trustanchor/GetTrustAnchorRequest.cs` |
| `TrustAnchorDetailResponse` | `src/AmazonIam/Models/TrustAnchorDetailResponse.cs` |
| `GetTrustAnchorError` | `src/AmazonIam/Errors/GetTrustAnchorError.cs` |
| `ValidationExceptionModel` | `src/AmazonIam/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonIam/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIam/Models/ResourceNotFoundException.cs` |
| `ServiceUnavailableException` | `src/AmazonIam/Models/ServiceUnavailableException.cs` |

### ListTrustAnchors2

- **Server group**: `DefaultAwsIdentityAndAccessManagementCrlApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListTrustAnchors2(ListTrustAnchors2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `pageSize` ← `PageSize`
- **Returns**: `ListTrustAnchorsResponse`
- **Result**: `Task<ApiResult<ListTrustAnchorsResponse, ListTrustAnchors2Error>> ListTrustAnchors2AsResult(ListTrustAnchors2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListTrustAnchors2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTrustAnchors2Request` | `src/AmazonIam/Requests/Trustanchor/ListTrustAnchors2Request.cs` |
| `ListTrustAnchorsResponse` | `src/AmazonIam/Models/ListTrustAnchorsResponse.cs` |
| `ListTrustAnchors2Error` | `src/AmazonIam/Errors/ListTrustAnchors2Error.cs` |
| `ValidationExceptionModel` | `src/AmazonIam/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonIam/Models/AccessDeniedException.cs` |
| `ServiceUnavailableException` | `src/AmazonIam/Models/ServiceUnavailableException.cs` |

### UpdateTrustAnchor

- **Server group**: `DefaultAwsIdentityAndAccessManagementCrlApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateTrustAnchor(UpdateTrustAnchorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TrustAnchorId`
- **Returns**: `TrustAnchorDetailResponse`
- **Result**: `Task<ApiResult<TrustAnchorDetailResponse, UpdateTrustAnchorError>> UpdateTrustAnchorAsResult(UpdateTrustAnchorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateTrustAnchorError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateTrustAnchorRequest` | `src/AmazonIam/Requests/Trustanchor/UpdateTrustAnchorRequest.cs` |
| `TrustanchorRequest` | `src/AmazonIam/Models/TrustanchorRequest.cs` |
| `TrustAnchorDetailResponse` | `src/AmazonIam/Models/TrustAnchorDetailResponse.cs` |
| `UpdateTrustAnchorError` | `src/AmazonIam/Errors/UpdateTrustAnchorError.cs` |
| `ValidationExceptionModel` | `src/AmazonIam/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonIam/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIam/Models/ResourceNotFoundException.cs` |
| `ServiceUnavailableException` | `src/AmazonIam/Models/ServiceUnavailableException.cs` |

