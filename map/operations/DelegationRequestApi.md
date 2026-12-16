<!-- Generated file — do not edit; regenerated with the SDK. -->

# DelegationRequestApi — operations

Accessor: `client.DelegationRequestApi` · Source: `src/AmazonIam/Api/DelegationRequestApi.cs` · 7 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AcceptDelegationRequest

- **Auth**: `options.Sigv4`
- **Signature**: `AcceptDelegationRequest(AcceptDelegationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, AcceptDelegationRequestError>> AcceptDelegationRequestAsResult(AcceptDelegationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AcceptDelegationRequestError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AcceptDelegationRequest` | `src/AmazonIam/Requests/DelegationRequestApi/AcceptDelegationRequest.cs` |
| `ActionAcceptDelegationRequestRequest` | `src/AmazonIam/Models/ActionAcceptDelegationRequestRequest.cs` |
| `AcceptDelegationRequestError` | `src/AmazonIam/Errors/AcceptDelegationRequestError.cs` |

### AssociateDelegationRequest

- **Auth**: `options.Sigv4`
- **Signature**: `AssociateDelegationRequest(AssociateDelegationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, AssociateDelegationRequestError>> AssociateDelegationRequestAsResult(AssociateDelegationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AssociateDelegationRequestError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AssociateDelegationRequest` | `src/AmazonIam/Requests/DelegationRequestApi/AssociateDelegationRequest.cs` |
| `ActionAssociateDelegationRequestRequest` | `src/AmazonIam/Models/ActionAssociateDelegationRequestRequest.cs` |
| `AssociateDelegationRequestError` | `src/AmazonIam/Errors/AssociateDelegationRequestError.cs` |

### CreateDelegationRequest

- **Auth**: `options.Sigv4`
- **Signature**: `CreateDelegationRequest(CreateDelegationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateDelegationRequestError>> CreateDelegationRequestAsResult(CreateDelegationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateDelegationRequestError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateDelegationRequest` | `src/AmazonIam/Requests/DelegationRequestApi/CreateDelegationRequest.cs` |
| `ActionCreateDelegationRequestRequest` | `src/AmazonIam/Models/ActionCreateDelegationRequestRequest.cs` |
| `CreateDelegationRequestError` | `src/AmazonIam/Errors/CreateDelegationRequestError.cs` |

### GetDelegationRequest

- **Auth**: `options.Sigv4`
- **Signature**: `GetDelegationRequest(GetDelegationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetDelegationRequestError>> GetDelegationRequestAsResult(GetDelegationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetDelegationRequestError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetDelegationRequest` | `src/AmazonIam/Requests/DelegationRequestApi/GetDelegationRequest.cs` |
| `ActionGetDelegationRequestRequest` | `src/AmazonIam/Models/ActionGetDelegationRequestRequest.cs` |
| `GetDelegationRequestError` | `src/AmazonIam/Errors/GetDelegationRequestError.cs` |

### ListDelegationRequests

- **Auth**: `options.Sigv4`
- **Signature**: `ListDelegationRequests(ListDelegationRequestsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListDelegationRequestsError>> ListDelegationRequestsAsResult(ListDelegationRequestsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListDelegationRequestsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDelegationRequestsOperationRequest` | `src/AmazonIam/Requests/DelegationRequestApi/ListDelegationRequestsOperationRequest.cs` |
| `ActionListDelegationRequestsRequest` | `src/AmazonIam/Models/ActionListDelegationRequestsRequest.cs` |
| `ListDelegationRequestsError` | `src/AmazonIam/Errors/ListDelegationRequestsError.cs` |

### RejectDelegationRequest

- **Auth**: `options.Sigv4`
- **Signature**: `RejectDelegationRequest(RejectDelegationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RejectDelegationRequestError>> RejectDelegationRequestAsResult(RejectDelegationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RejectDelegationRequestError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RejectDelegationRequest` | `src/AmazonIam/Requests/DelegationRequestApi/RejectDelegationRequest.cs` |
| `ActionRejectDelegationRequestRequest` | `src/AmazonIam/Models/ActionRejectDelegationRequestRequest.cs` |
| `RejectDelegationRequestError` | `src/AmazonIam/Errors/RejectDelegationRequestError.cs` |

### UpdateDelegationRequest

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateDelegationRequest(UpdateDelegationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UpdateDelegationRequestError>> UpdateDelegationRequestAsResult(UpdateDelegationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateDelegationRequestError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateDelegationRequest` | `src/AmazonIam/Requests/DelegationRequestApi/UpdateDelegationRequest.cs` |
| `ActionUpdateDelegationRequestRequest` | `src/AmazonIam/Models/ActionUpdateDelegationRequestRequest.cs` |
| `UpdateDelegationRequestError` | `src/AmazonIam/Errors/UpdateDelegationRequestError.cs` |

