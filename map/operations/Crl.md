<!-- Generated file — do not edit; regenerated with the SDK. -->

# Crl — operations

Accessor: `client.Crl` · Source: `src/AmazonIam/Api/Crl.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteCrl

- **Server group**: `DefaultAwsIdentityAndAccessManagementCrlApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteCrl(DeleteCrlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CrlId`
- **Returns**: `CrlDetailResponse`
- **Result**: `Task<ApiResult<CrlDetailResponse, DeleteCrlError>> DeleteCrlAsResult(DeleteCrlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteCrlError>` — **Case A (typed)**
- **Error accessors**: `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteCrlRequest` | `src/AmazonIam/Requests/Crl/DeleteCrlRequest.cs` |
| `CrlDetailResponse` | `src/AmazonIam/Models/CrlDetailResponse.cs` |
| `DeleteCrlError` | `src/AmazonIam/Errors/DeleteCrlError.cs` |
| `AccessDeniedException` | `src/AmazonIam/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIam/Models/ResourceNotFoundException.cs` |
| `ServiceUnavailableException` | `src/AmazonIam/Models/ServiceUnavailableException.cs` |

### GetCrl

- **Server group**: `DefaultAwsIdentityAndAccessManagementCrlApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetCrl(GetCrlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CrlId`
- **Returns**: `CrlDetailResponse`
- **Result**: `Task<ApiResult<CrlDetailResponse, GetCrlError>> GetCrlAsResult(GetCrlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetCrlError>` — **Case A (typed)**
- **Error accessors**: `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCrlRequest` | `src/AmazonIam/Requests/Crl/GetCrlRequest.cs` |
| `CrlDetailResponse` | `src/AmazonIam/Models/CrlDetailResponse.cs` |
| `GetCrlError` | `src/AmazonIam/Errors/GetCrlError.cs` |
| `ResourceNotFoundException` | `src/AmazonIam/Models/ResourceNotFoundException.cs` |
| `ServiceUnavailableException` | `src/AmazonIam/Models/ServiceUnavailableException.cs` |

### ImportCrl

- **Server group**: `DefaultAwsIdentityAndAccessManagementCrlApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ImportCrl(ImportCrlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CrlDetailResponse`
- **Result**: `Task<ApiResult<CrlDetailResponse, ImportCrlError>> ImportCrlAsResult(ImportCrlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ImportCrlError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ImportCrlRequest` | `src/AmazonIam/Requests/Crl/ImportCrlRequest.cs` |
| `CrlsRequest` | `src/AmazonIam/Models/CrlsRequest.cs` |
| `CrlDetailResponse` | `src/AmazonIam/Models/CrlDetailResponse.cs` |
| `ImportCrlError` | `src/AmazonIam/Errors/ImportCrlError.cs` |
| `ValidationExceptionModel` | `src/AmazonIam/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonIam/Models/AccessDeniedException.cs` |
| `ServiceUnavailableException` | `src/AmazonIam/Models/ServiceUnavailableException.cs` |

### ListCrls

- **Server group**: `DefaultAwsIdentityAndAccessManagementCrlApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListCrls(ListCrlsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `pageSize` ← `PageSize`
- **Returns**: `ListCrlsResponse`
- **Result**: `Task<ApiResult<ListCrlsResponse, ListCrlsError>> ListCrlsAsResult(ListCrlsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListCrlsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListCrlsRequest` | `src/AmazonIam/Requests/Crl/ListCrlsRequest.cs` |
| `ListCrlsResponse` | `src/AmazonIam/Models/ListCrlsResponse.cs` |
| `ListCrlsError` | `src/AmazonIam/Errors/ListCrlsError.cs` |
| `ValidationExceptionModel` | `src/AmazonIam/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonIam/Models/AccessDeniedException.cs` |
| `ServiceUnavailableException` | `src/AmazonIam/Models/ServiceUnavailableException.cs` |

### UpdateCrl

- **Server group**: `DefaultAwsIdentityAndAccessManagementCrlApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateCrl(UpdateCrlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CrlId`
- **Returns**: `CrlDetailResponse`
- **Result**: `Task<ApiResult<CrlDetailResponse, UpdateCrlError>> UpdateCrlAsResult(UpdateCrlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateCrlError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateCrlRequest` | `src/AmazonIam/Requests/Crl/UpdateCrlRequest.cs` |
| `CrlRequest` | `src/AmazonIam/Models/CrlRequest.cs` |
| `CrlDetailResponse` | `src/AmazonIam/Models/CrlDetailResponse.cs` |
| `UpdateCrlError` | `src/AmazonIam/Errors/UpdateCrlError.cs` |
| `ValidationExceptionModel` | `src/AmazonIam/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonIam/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIam/Models/ResourceNotFoundException.cs` |
| `ServiceUnavailableException` | `src/AmazonIam/Models/ServiceUnavailableException.cs` |

