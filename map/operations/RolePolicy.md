<!-- Generated file — do not edit; regenerated with the SDK. -->

# RolePolicy — operations

Accessor: `client.RolePolicy` · Source: `src/AmazonIam/Api/RolePolicy.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AttachRolePolicy2

- **Auth**: `options.Sigv4`
- **Signature**: `AttachRolePolicy2(AttachRolePolicy2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, AttachRolePolicy2Error>> AttachRolePolicy2AsResult(AttachRolePolicy2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AttachRolePolicy2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AttachRolePolicy2Request` | `src/AmazonIam/Requests/RolePolicy/AttachRolePolicy2Request.cs` |
| `ActionAttachRolePolicyRequest` | `src/AmazonIam/Models/ActionAttachRolePolicyRequest.cs` |
| `AttachRolePolicy2Error` | `src/AmazonIam/Errors/AttachRolePolicy2Error.cs` |

### DeleteRolePolicy

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteRolePolicy(DeleteRolePolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteRolePolicyError>> DeleteRolePolicyAsResult(DeleteRolePolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteRolePolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteRolePolicyOperationRequest` | `src/AmazonIam/Requests/RolePolicy/DeleteRolePolicyOperationRequest.cs` |
| `ActionDeleteRolePolicyRequest` | `src/AmazonIam/Models/ActionDeleteRolePolicyRequest.cs` |
| `DeleteRolePolicyError` | `src/AmazonIam/Errors/DeleteRolePolicyError.cs` |

### DetachRolePolicy2

- **Auth**: `options.Sigv4`
- **Signature**: `DetachRolePolicy2(DetachRolePolicy2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DetachRolePolicy2Error>> DetachRolePolicy2AsResult(DetachRolePolicy2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DetachRolePolicy2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DetachRolePolicy2Request` | `src/AmazonIam/Requests/RolePolicy/DetachRolePolicy2Request.cs` |
| `ActionDetachRolePolicyRequest` | `src/AmazonIam/Models/ActionDetachRolePolicyRequest.cs` |
| `DetachRolePolicy2Error` | `src/AmazonIam/Errors/DetachRolePolicy2Error.cs` |

### GetRolePolicy

- **Auth**: `options.Sigv4`
- **Signature**: `GetRolePolicy(GetRolePolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetRolePolicyError>> GetRolePolicyAsResult(GetRolePolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetRolePolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetRolePolicyOperationRequest` | `src/AmazonIam/Requests/RolePolicy/GetRolePolicyOperationRequest.cs` |
| `ActionGetRolePolicyRequest` | `src/AmazonIam/Models/ActionGetRolePolicyRequest.cs` |
| `GetRolePolicyError` | `src/AmazonIam/Errors/GetRolePolicyError.cs` |

### ListRolePolicies

- **Auth**: `options.Sigv4`
- **Signature**: `ListRolePolicies(ListRolePoliciesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListRolePoliciesError>> ListRolePoliciesAsResult(ListRolePoliciesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListRolePoliciesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListRolePoliciesOperationRequest` | `src/AmazonIam/Requests/RolePolicy/ListRolePoliciesOperationRequest.cs` |
| `ActionListRolePoliciesRequest` | `src/AmazonIam/Models/ActionListRolePoliciesRequest.cs` |
| `ListRolePoliciesError` | `src/AmazonIam/Errors/ListRolePoliciesError.cs` |

### PutRolePolicy

- **Auth**: `options.Sigv4`
- **Signature**: `PutRolePolicy(PutRolePolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, PutRolePolicyError>> PutRolePolicyAsResult(PutRolePolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutRolePolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutRolePolicyOperationRequest` | `src/AmazonIam/Requests/RolePolicy/PutRolePolicyOperationRequest.cs` |
| `ActionPutRolePolicyRequest` | `src/AmazonIam/Models/ActionPutRolePolicyRequest.cs` |
| `PutRolePolicyError` | `src/AmazonIam/Errors/PutRolePolicyError.cs` |

