<!-- Generated file — do not edit; regenerated with the SDK. -->

# AccessKeys — operations

Accessor: `client.AccessKeys` · Source: `src/AmazonIam/Api/AccessKeys.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateAccessKey

- **Auth**: `options.Sigv4`
- **Signature**: `CreateAccessKey(CreateAccessKeyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateAccessKeyError>> CreateAccessKeyAsResult(CreateAccessKeyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateAccessKeyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateAccessKeyOperationRequest` | `src/AmazonIam/Requests/AccessKeys/CreateAccessKeyOperationRequest.cs` |
| `ActionCreateAccessKeyRequest` | `src/AmazonIam/Models/ActionCreateAccessKeyRequest.cs` |
| `CreateAccessKeyError` | `src/AmazonIam/Errors/CreateAccessKeyError.cs` |

### DeleteAccessKey

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteAccessKey(DeleteAccessKeyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteAccessKeyError>> DeleteAccessKeyAsResult(DeleteAccessKeyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteAccessKeyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteAccessKeyOperationRequest` | `src/AmazonIam/Requests/AccessKeys/DeleteAccessKeyOperationRequest.cs` |
| `ActionDeleteAccessKeyRequest` | `src/AmazonIam/Models/ActionDeleteAccessKeyRequest.cs` |
| `DeleteAccessKeyError` | `src/AmazonIam/Errors/DeleteAccessKeyError.cs` |

### ListAccessKeys

- **Auth**: `options.Sigv4`
- **Signature**: `ListAccessKeys(ListAccessKeysOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListAccessKeysError>> ListAccessKeysAsResult(ListAccessKeysOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListAccessKeysError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAccessKeysOperationRequest` | `src/AmazonIam/Requests/AccessKeys/ListAccessKeysOperationRequest.cs` |
| `ActionListAccessKeysRequest` | `src/AmazonIam/Models/ActionListAccessKeysRequest.cs` |
| `ListAccessKeysError` | `src/AmazonIam/Errors/ListAccessKeysError.cs` |

### UpdateAccessKey

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateAccessKey(UpdateAccessKeyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UpdateAccessKeyError>> UpdateAccessKeyAsResult(UpdateAccessKeyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateAccessKeyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateAccessKeyOperationRequest` | `src/AmazonIam/Requests/AccessKeys/UpdateAccessKeyOperationRequest.cs` |
| `ActionUpdateAccessKeyRequest` | `src/AmazonIam/Models/ActionUpdateAccessKeyRequest.cs` |
| `UpdateAccessKeyError` | `src/AmazonIam/Errors/UpdateAccessKeyError.cs` |

