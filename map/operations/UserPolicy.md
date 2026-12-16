<!-- Generated file — do not edit; regenerated with the SDK. -->

# UserPolicy — operations

Accessor: `client.UserPolicy` · Source: `src/AmazonIam/Api/UserPolicy.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AttachUserPolicy2

- **Auth**: `options.Sigv4`
- **Signature**: `AttachUserPolicy2(AttachUserPolicy2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, AttachUserPolicy2Error>> AttachUserPolicy2AsResult(AttachUserPolicy2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AttachUserPolicy2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AttachUserPolicy2Request` | `src/AmazonIam/Requests/UserPolicy/AttachUserPolicy2Request.cs` |
| `ActionAttachUserPolicyRequest` | `src/AmazonIam/Models/ActionAttachUserPolicyRequest.cs` |
| `AttachUserPolicy2Error` | `src/AmazonIam/Errors/AttachUserPolicy2Error.cs` |

### DeleteUserPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteUserPolicy(DeleteUserPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteUserPolicyError>> DeleteUserPolicyAsResult(DeleteUserPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteUserPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteUserPolicyOperationRequest` | `src/AmazonIam/Requests/UserPolicy/DeleteUserPolicyOperationRequest.cs` |
| `ActionDeleteUserPolicyRequest` | `src/AmazonIam/Models/ActionDeleteUserPolicyRequest.cs` |
| `DeleteUserPolicyError` | `src/AmazonIam/Errors/DeleteUserPolicyError.cs` |

### DetachUserPolicy2

- **Auth**: `options.Sigv4`
- **Signature**: `DetachUserPolicy2(DetachUserPolicy2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DetachUserPolicy2Error>> DetachUserPolicy2AsResult(DetachUserPolicy2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DetachUserPolicy2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DetachUserPolicy2Request` | `src/AmazonIam/Requests/UserPolicy/DetachUserPolicy2Request.cs` |
| `ActionDetachUserPolicyRequest` | `src/AmazonIam/Models/ActionDetachUserPolicyRequest.cs` |
| `DetachUserPolicy2Error` | `src/AmazonIam/Errors/DetachUserPolicy2Error.cs` |

### GetUserPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `GetUserPolicy(GetUserPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetUserPolicyError>> GetUserPolicyAsResult(GetUserPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetUserPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetUserPolicyOperationRequest` | `src/AmazonIam/Requests/UserPolicy/GetUserPolicyOperationRequest.cs` |
| `ActionGetUserPolicyRequest` | `src/AmazonIam/Models/ActionGetUserPolicyRequest.cs` |
| `GetUserPolicyError` | `src/AmazonIam/Errors/GetUserPolicyError.cs` |

### ListUserPolicies

- **Auth**: `options.Sigv4`
- **Signature**: `ListUserPolicies(ListUserPoliciesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListUserPoliciesError>> ListUserPoliciesAsResult(ListUserPoliciesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListUserPoliciesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListUserPoliciesOperationRequest` | `src/AmazonIam/Requests/UserPolicy/ListUserPoliciesOperationRequest.cs` |
| `ActionListUserPoliciesRequest` | `src/AmazonIam/Models/ActionListUserPoliciesRequest.cs` |
| `ListUserPoliciesError` | `src/AmazonIam/Errors/ListUserPoliciesError.cs` |

### PutUserPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `PutUserPolicy(PutUserPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, PutUserPolicyError>> PutUserPolicyAsResult(PutUserPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutUserPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutUserPolicyOperationRequest` | `src/AmazonIam/Requests/UserPolicy/PutUserPolicyOperationRequest.cs` |
| `ActionPutUserPolicyRequest` | `src/AmazonIam/Models/ActionPutUserPolicyRequest.cs` |
| `PutUserPolicyError` | `src/AmazonIam/Errors/PutUserPolicyError.cs` |

