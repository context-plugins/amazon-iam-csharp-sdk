<!-- Generated file — do not edit; regenerated with the SDK. -->

# ServerCertificateApi — operations

Accessor: `client.ServerCertificateApi` · Source: `src/AmazonIam/Api/ServerCertificateApi.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteServerCertificate

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteServerCertificate(DeleteServerCertificateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteServerCertificateError>> DeleteServerCertificateAsResult(DeleteServerCertificateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteServerCertificateError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteServerCertificateOperationRequest` | `src/AmazonIam/Requests/ServerCertificateApi/DeleteServerCertificateOperationRequest.cs` |
| `ActionDeleteServerCertificateRequest` | `src/AmazonIam/Models/ActionDeleteServerCertificateRequest.cs` |
| `DeleteServerCertificateError` | `src/AmazonIam/Errors/DeleteServerCertificateError.cs` |

### GetServerCertificate

- **Auth**: `options.Sigv4`
- **Signature**: `GetServerCertificate(GetServerCertificateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetServerCertificateError>> GetServerCertificateAsResult(GetServerCertificateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetServerCertificateError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetServerCertificateOperationRequest` | `src/AmazonIam/Requests/ServerCertificateApi/GetServerCertificateOperationRequest.cs` |
| `ActionGetServerCertificateRequest` | `src/AmazonIam/Models/ActionGetServerCertificateRequest.cs` |
| `GetServerCertificateError` | `src/AmazonIam/Errors/GetServerCertificateError.cs` |

### ListServerCertificates

- **Auth**: `options.Sigv4`
- **Signature**: `ListServerCertificates(ListServerCertificatesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListServerCertificatesError>> ListServerCertificatesAsResult(ListServerCertificatesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListServerCertificatesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListServerCertificatesOperationRequest` | `src/AmazonIam/Requests/ServerCertificateApi/ListServerCertificatesOperationRequest.cs` |
| `ActionListServerCertificatesRequest` | `src/AmazonIam/Models/ActionListServerCertificatesRequest.cs` |
| `ListServerCertificatesError` | `src/AmazonIam/Errors/ListServerCertificatesError.cs` |

### TagServerCertificate

- **Auth**: `options.Sigv4`
- **Signature**: `TagServerCertificate(TagServerCertificateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, TagServerCertificateError>> TagServerCertificateAsResult(TagServerCertificateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<TagServerCertificateError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TagServerCertificateOperationRequest` | `src/AmazonIam/Requests/ServerCertificateApi/TagServerCertificateOperationRequest.cs` |
| `ActionTagServerCertificateRequest` | `src/AmazonIam/Models/ActionTagServerCertificateRequest.cs` |
| `TagServerCertificateError` | `src/AmazonIam/Errors/TagServerCertificateError.cs` |

### UntagServerCertificate

- **Auth**: `options.Sigv4`
- **Signature**: `UntagServerCertificate(UntagServerCertificateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UntagServerCertificateError>> UntagServerCertificateAsResult(UntagServerCertificateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UntagServerCertificateError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UntagServerCertificateOperationRequest` | `src/AmazonIam/Requests/ServerCertificateApi/UntagServerCertificateOperationRequest.cs` |
| `ActionUntagServerCertificateRequest` | `src/AmazonIam/Models/ActionUntagServerCertificateRequest.cs` |
| `UntagServerCertificateError` | `src/AmazonIam/Errors/UntagServerCertificateError.cs` |

### UpdateServerCertificate

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateServerCertificate(UpdateServerCertificateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UpdateServerCertificateError>> UpdateServerCertificateAsResult(UpdateServerCertificateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateServerCertificateError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateServerCertificateOperationRequest` | `src/AmazonIam/Requests/ServerCertificateApi/UpdateServerCertificateOperationRequest.cs` |
| `ActionUpdateServerCertificateRequest` | `src/AmazonIam/Models/ActionUpdateServerCertificateRequest.cs` |
| `UpdateServerCertificateError` | `src/AmazonIam/Errors/UpdateServerCertificateError.cs` |

