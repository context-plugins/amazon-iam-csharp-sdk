<!-- Generated file — do not edit; regenerated with the SDK. -->

# Disable — operations

Accessor: `client.Disable` · Source: `src/AmazonIam/Api/Disable.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DisableCrl

- **Server group**: `DefaultAwsIdentityAndAccessManagementCrlApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DisableCrl(DisableCrlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CrlId`
- **Returns**: `CrlDetailResponse`
- **Result**: `Task<ApiResult<CrlDetailResponse, DisableCrlError>> DisableCrlAsResult(DisableCrlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DisableCrlError>` — **Case A (typed)**
- **Error accessors**: `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisableCrlRequest` | `src/AmazonIam/Requests/Disable/DisableCrlRequest.cs` |
| `CrlDetailResponse` | `src/AmazonIam/Models/CrlDetailResponse.cs` |
| `DisableCrlError` | `src/AmazonIam/Errors/DisableCrlError.cs` |
| `AccessDeniedException` | `src/AmazonIam/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIam/Models/ResourceNotFoundException.cs` |
| `ServiceUnavailableException` | `src/AmazonIam/Models/ServiceUnavailableException.cs` |

### DisableProfile

- **Server group**: `DefaultAwsIdentityAndAccessManagementCrlApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DisableProfile(DisableProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProfileId`
- **Returns**: `ProfileDetailResponse`
- **Result**: `Task<ApiResult<ProfileDetailResponse, DisableProfileError>> DisableProfileAsResult(DisableProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DisableProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisableProfileRequest` | `src/AmazonIam/Requests/Disable/DisableProfileRequest.cs` |
| `ProfileDetailResponse` | `src/AmazonIam/Models/ProfileDetailResponse.cs` |
| `DisableProfileError` | `src/AmazonIam/Errors/DisableProfileError.cs` |
| `AccessDeniedException` | `src/AmazonIam/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIam/Models/ResourceNotFoundException.cs` |
| `ServiceUnavailableException` | `src/AmazonIam/Models/ServiceUnavailableException.cs` |

### DisableTrustAnchor

- **Server group**: `DefaultAwsIdentityAndAccessManagementCrlApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DisableTrustAnchor(DisableTrustAnchorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TrustAnchorId`
- **Returns**: `TrustAnchorDetailResponse`
- **Result**: `Task<ApiResult<TrustAnchorDetailResponse, DisableTrustAnchorError>> DisableTrustAnchorAsResult(DisableTrustAnchorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DisableTrustAnchorError>` — **Case A (typed)**
- **Error accessors**: `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisableTrustAnchorRequest` | `src/AmazonIam/Requests/Disable/DisableTrustAnchorRequest.cs` |
| `TrustAnchorDetailResponse` | `src/AmazonIam/Models/TrustAnchorDetailResponse.cs` |
| `DisableTrustAnchorError` | `src/AmazonIam/Errors/DisableTrustAnchorError.cs` |
| `AccessDeniedException` | `src/AmazonIam/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIam/Models/ResourceNotFoundException.cs` |
| `ServiceUnavailableException` | `src/AmazonIam/Models/ServiceUnavailableException.cs` |

