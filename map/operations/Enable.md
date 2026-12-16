<!-- Generated file — do not edit; regenerated with the SDK. -->

# Enable — operations

Accessor: `client.Enable` · Source: `src/AmazonIam/Api/Enable.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### EnableCrl

- **Server group**: `DefaultAwsIdentityAndAccessManagementCrlApi`
- **Auth**: `options.Sigv4`
- **Signature**: `EnableCrl(EnableCrlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CrlId`
- **Returns**: `CrlDetailResponse`
- **Result**: `Task<ApiResult<CrlDetailResponse, EnableCrlError>> EnableCrlAsResult(EnableCrlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<EnableCrlError>` — **Case A (typed)**
- **Error accessors**: `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `EnableCrlRequest` | `src/AmazonIam/Requests/Enable/EnableCrlRequest.cs` |
| `CrlDetailResponse` | `src/AmazonIam/Models/CrlDetailResponse.cs` |
| `EnableCrlError` | `src/AmazonIam/Errors/EnableCrlError.cs` |
| `AccessDeniedException` | `src/AmazonIam/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIam/Models/ResourceNotFoundException.cs` |
| `ServiceUnavailableException` | `src/AmazonIam/Models/ServiceUnavailableException.cs` |

### EnableProfile

- **Server group**: `DefaultAwsIdentityAndAccessManagementCrlApi`
- **Auth**: `options.Sigv4`
- **Signature**: `EnableProfile(EnableProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProfileId`
- **Returns**: `ProfileDetailResponse`
- **Result**: `Task<ApiResult<ProfileDetailResponse, EnableProfileError>> EnableProfileAsResult(EnableProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<EnableProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `EnableProfileRequest` | `src/AmazonIam/Requests/Enable/EnableProfileRequest.cs` |
| `ProfileDetailResponse` | `src/AmazonIam/Models/ProfileDetailResponse.cs` |
| `EnableProfileError` | `src/AmazonIam/Errors/EnableProfileError.cs` |
| `AccessDeniedException` | `src/AmazonIam/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIam/Models/ResourceNotFoundException.cs` |
| `ServiceUnavailableException` | `src/AmazonIam/Models/ServiceUnavailableException.cs` |

### EnableTrustAnchor

- **Server group**: `DefaultAwsIdentityAndAccessManagementCrlApi`
- **Auth**: `options.Sigv4`
- **Signature**: `EnableTrustAnchor(EnableTrustAnchorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TrustAnchorId`
- **Returns**: `TrustAnchorDetailResponse`
- **Result**: `Task<ApiResult<TrustAnchorDetailResponse, EnableTrustAnchorError>> EnableTrustAnchorAsResult(EnableTrustAnchorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<EnableTrustAnchorError>` — **Case A (typed)**
- **Error accessors**: `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `EnableTrustAnchorRequest` | `src/AmazonIam/Requests/Enable/EnableTrustAnchorRequest.cs` |
| `TrustAnchorDetailResponse` | `src/AmazonIam/Models/TrustAnchorDetailResponse.cs` |
| `EnableTrustAnchorError` | `src/AmazonIam/Errors/EnableTrustAnchorError.cs` |
| `AccessDeniedException` | `src/AmazonIam/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIam/Models/ResourceNotFoundException.cs` |
| `ServiceUnavailableException` | `src/AmazonIam/Models/ServiceUnavailableException.cs` |

