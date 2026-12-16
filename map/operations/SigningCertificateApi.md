<!-- Generated file — do not edit; regenerated with the SDK. -->

# SigningCertificateApi — operations

Accessor: `client.SigningCertificateApi` · Source: `src/AmazonIam/Api/SigningCertificateApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteSigningCertificate

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteSigningCertificate(DeleteSigningCertificateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteSigningCertificateError>> DeleteSigningCertificateAsResult(DeleteSigningCertificateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteSigningCertificateError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteSigningCertificateOperationRequest` | `src/AmazonIam/Requests/SigningCertificateApi/DeleteSigningCertificateOperationRequest.cs` |
| `ActionDeleteSigningCertificateRequest` | `src/AmazonIam/Models/ActionDeleteSigningCertificateRequest.cs` |
| `DeleteSigningCertificateError` | `src/AmazonIam/Errors/DeleteSigningCertificateError.cs` |

### ListSigningCertificates

- **Auth**: `options.Sigv4`
- **Signature**: `ListSigningCertificates(ListSigningCertificatesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListSigningCertificatesError>> ListSigningCertificatesAsResult(ListSigningCertificatesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListSigningCertificatesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListSigningCertificatesOperationRequest` | `src/AmazonIam/Requests/SigningCertificateApi/ListSigningCertificatesOperationRequest.cs` |
| `ActionListSigningCertificatesRequest` | `src/AmazonIam/Models/ActionListSigningCertificatesRequest.cs` |
| `ListSigningCertificatesError` | `src/AmazonIam/Errors/ListSigningCertificatesError.cs` |

### UpdateSigningCertificate

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateSigningCertificate(UpdateSigningCertificateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UpdateSigningCertificateError>> UpdateSigningCertificateAsResult(UpdateSigningCertificateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateSigningCertificateError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateSigningCertificateOperationRequest` | `src/AmazonIam/Requests/SigningCertificateApi/UpdateSigningCertificateOperationRequest.cs` |
| `ActionUpdateSigningCertificateRequest` | `src/AmazonIam/Models/ActionUpdateSigningCertificateRequest.cs` |
| `UpdateSigningCertificateError` | `src/AmazonIam/Errors/UpdateSigningCertificateError.cs` |

