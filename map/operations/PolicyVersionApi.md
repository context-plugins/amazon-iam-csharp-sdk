<!-- Generated file — do not edit; regenerated with the SDK. -->

# PolicyVersionApi — operations

Accessor: `client.PolicyVersionApi` · Source: `src/AmazonIam/Api/PolicyVersionApi.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreatePolicyVersion

- **Auth**: `options.Sigv4`
- **Signature**: `CreatePolicyVersion(CreatePolicyVersionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreatePolicyVersionError>> CreatePolicyVersionAsResult(CreatePolicyVersionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreatePolicyVersionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreatePolicyVersionOperationRequest` | `src/AmazonIam/Requests/PolicyVersionApi/CreatePolicyVersionOperationRequest.cs` |
| `ActionCreatePolicyVersionRequest` | `src/AmazonIam/Models/ActionCreatePolicyVersionRequest.cs` |
| `CreatePolicyVersionError` | `src/AmazonIam/Errors/CreatePolicyVersionError.cs` |

### DeletePolicyVersion

- **Auth**: `options.Sigv4`
- **Signature**: `DeletePolicyVersion(DeletePolicyVersionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeletePolicyVersionError>> DeletePolicyVersionAsResult(DeletePolicyVersionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeletePolicyVersionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeletePolicyVersionOperationRequest` | `src/AmazonIam/Requests/PolicyVersionApi/DeletePolicyVersionOperationRequest.cs` |
| `ActionDeletePolicyVersionRequest` | `src/AmazonIam/Models/ActionDeletePolicyVersionRequest.cs` |
| `DeletePolicyVersionError` | `src/AmazonIam/Errors/DeletePolicyVersionError.cs` |

### GetPolicyVersion

- **Auth**: `options.Sigv4`
- **Signature**: `GetPolicyVersion(GetPolicyVersionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetPolicyVersionError>> GetPolicyVersionAsResult(GetPolicyVersionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetPolicyVersionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetPolicyVersionOperationRequest` | `src/AmazonIam/Requests/PolicyVersionApi/GetPolicyVersionOperationRequest.cs` |
| `ActionGetPolicyVersionRequest` | `src/AmazonIam/Models/ActionGetPolicyVersionRequest.cs` |
| `GetPolicyVersionError` | `src/AmazonIam/Errors/GetPolicyVersionError.cs` |

### ListPolicyVersions

- **Auth**: `options.Sigv4`
- **Signature**: `ListPolicyVersions(ListPolicyVersionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListPolicyVersionsError>> ListPolicyVersionsAsResult(ListPolicyVersionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListPolicyVersionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPolicyVersionsOperationRequest` | `src/AmazonIam/Requests/PolicyVersionApi/ListPolicyVersionsOperationRequest.cs` |
| `ActionListPolicyVersionsRequest` | `src/AmazonIam/Models/ActionListPolicyVersionsRequest.cs` |
| `ListPolicyVersionsError` | `src/AmazonIam/Errors/ListPolicyVersionsError.cs` |

