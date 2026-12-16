<!-- Generated file — do not edit; regenerated with the SDK. -->

# SshPublicKeyApi — operations

Accessor: `client.SshPublicKeyApi` · Source: `src/AmazonIam/Api/SshPublicKeyApi.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteSshPublicKey

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteSshPublicKey(DeleteSshPublicKeyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteSshPublicKeyError>> DeleteSshPublicKeyAsResult(DeleteSshPublicKeyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteSshPublicKeyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteSshPublicKeyOperationRequest` | `src/AmazonIam/Requests/SshPublicKeyApi/DeleteSshPublicKeyOperationRequest.cs` |
| `ActionDeleteSshPublicKeyRequest` | `src/AmazonIam/Models/ActionDeleteSshPublicKeyRequest.cs` |
| `DeleteSshPublicKeyError` | `src/AmazonIam/Errors/DeleteSshPublicKeyError.cs` |

### GetSshPublicKey

- **Auth**: `options.Sigv4`
- **Signature**: `GetSshPublicKey(GetSshPublicKeyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetSshPublicKeyError>> GetSshPublicKeyAsResult(GetSshPublicKeyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetSshPublicKeyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetSshPublicKeyOperationRequest` | `src/AmazonIam/Requests/SshPublicKeyApi/GetSshPublicKeyOperationRequest.cs` |
| `ActionGetSshPublicKeyRequest` | `src/AmazonIam/Models/ActionGetSshPublicKeyRequest.cs` |
| `GetSshPublicKeyError` | `src/AmazonIam/Errors/GetSshPublicKeyError.cs` |

### ListSshPublicKeys

- **Auth**: `options.Sigv4`
- **Signature**: `ListSshPublicKeys(ListSshPublicKeysOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListSshPublicKeysError>> ListSshPublicKeysAsResult(ListSshPublicKeysOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListSshPublicKeysError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListSshPublicKeysOperationRequest` | `src/AmazonIam/Requests/SshPublicKeyApi/ListSshPublicKeysOperationRequest.cs` |
| `ActionListSshPublicKeysRequest` | `src/AmazonIam/Models/ActionListSshPublicKeysRequest.cs` |
| `ListSshPublicKeysError` | `src/AmazonIam/Errors/ListSshPublicKeysError.cs` |

### UpdateSshPublicKey

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateSshPublicKey(UpdateSshPublicKeyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UpdateSshPublicKeyError>> UpdateSshPublicKeyAsResult(UpdateSshPublicKeyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateSshPublicKeyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateSshPublicKeyOperationRequest` | `src/AmazonIam/Requests/SshPublicKeyApi/UpdateSshPublicKeyOperationRequest.cs` |
| `ActionUpdateSshPublicKeyRequest` | `src/AmazonIam/Models/ActionUpdateSshPublicKeyRequest.cs` |
| `UpdateSshPublicKeyError` | `src/AmazonIam/Errors/UpdateSshPublicKeyError.cs` |

