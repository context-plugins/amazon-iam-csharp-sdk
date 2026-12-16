<!-- Generated file — do not edit; regenerated with the SDK. -->

# GroupPolicy — operations

Accessor: `client.GroupPolicy` · Source: `src/AmazonIam/Api/GroupPolicy.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AttachGroupPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `AttachGroupPolicy(AttachGroupPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, AttachGroupPolicyError>> AttachGroupPolicyAsResult(AttachGroupPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AttachGroupPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AttachGroupPolicyOperationRequest` | `src/AmazonIam/Requests/GroupPolicy/AttachGroupPolicyOperationRequest.cs` |
| `ActionAttachGroupPolicyRequest` | `src/AmazonIam/Models/ActionAttachGroupPolicyRequest.cs` |
| `AttachGroupPolicyError` | `src/AmazonIam/Errors/AttachGroupPolicyError.cs` |

### DeleteGroupPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteGroupPolicy(DeleteGroupPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteGroupPolicyError>> DeleteGroupPolicyAsResult(DeleteGroupPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteGroupPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteGroupPolicyOperationRequest` | `src/AmazonIam/Requests/GroupPolicy/DeleteGroupPolicyOperationRequest.cs` |
| `ActionDeleteGroupPolicyRequest` | `src/AmazonIam/Models/ActionDeleteGroupPolicyRequest.cs` |
| `DeleteGroupPolicyError` | `src/AmazonIam/Errors/DeleteGroupPolicyError.cs` |

### DetachGroupPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `DetachGroupPolicy(DetachGroupPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DetachGroupPolicyError>> DetachGroupPolicyAsResult(DetachGroupPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DetachGroupPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DetachGroupPolicyOperationRequest` | `src/AmazonIam/Requests/GroupPolicy/DetachGroupPolicyOperationRequest.cs` |
| `ActionDetachGroupPolicyRequest` | `src/AmazonIam/Models/ActionDetachGroupPolicyRequest.cs` |
| `DetachGroupPolicyError` | `src/AmazonIam/Errors/DetachGroupPolicyError.cs` |

### GetGroupPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `GetGroupPolicy(GetGroupPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetGroupPolicyError>> GetGroupPolicyAsResult(GetGroupPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetGroupPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetGroupPolicyOperationRequest` | `src/AmazonIam/Requests/GroupPolicy/GetGroupPolicyOperationRequest.cs` |
| `ActionGetGroupPolicyRequest` | `src/AmazonIam/Models/ActionGetGroupPolicyRequest.cs` |
| `GetGroupPolicyError` | `src/AmazonIam/Errors/GetGroupPolicyError.cs` |

### ListGroupPolicies

- **Auth**: `options.Sigv4`
- **Signature**: `ListGroupPolicies(ListGroupPoliciesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListGroupPoliciesError>> ListGroupPoliciesAsResult(ListGroupPoliciesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListGroupPoliciesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListGroupPoliciesOperationRequest` | `src/AmazonIam/Requests/GroupPolicy/ListGroupPoliciesOperationRequest.cs` |
| `ActionListGroupPoliciesRequest` | `src/AmazonIam/Models/ActionListGroupPoliciesRequest.cs` |
| `ListGroupPoliciesError` | `src/AmazonIam/Errors/ListGroupPoliciesError.cs` |

### PutGroupPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `PutGroupPolicy(PutGroupPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, PutGroupPolicyError>> PutGroupPolicyAsResult(PutGroupPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutGroupPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutGroupPolicyOperationRequest` | `src/AmazonIam/Requests/GroupPolicy/PutGroupPolicyOperationRequest.cs` |
| `ActionPutGroupPolicyRequest` | `src/AmazonIam/Models/ActionPutGroupPolicyRequest.cs` |
| `PutGroupPolicyError` | `src/AmazonIam/Errors/PutGroupPolicyError.cs` |

