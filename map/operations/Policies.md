<!-- Generated file — do not edit; regenerated with the SDK. -->

# Policies — operations

Accessor: `client.Policies` · Source: `src/AmazonIam/Api/Policies.cs` · 10 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AttachRolePolicy

- **Auth**: `options.Sigv4`
- **Signature**: `AttachRolePolicy(AttachRolePolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, AttachRolePolicyError>> AttachRolePolicyAsResult(AttachRolePolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AttachRolePolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AttachRolePolicyOperationRequest` | `src/AmazonIam/Requests/Policies/AttachRolePolicyOperationRequest.cs` |
| `ActionAttachRolePolicyRequest` | `src/AmazonIam/Models/ActionAttachRolePolicyRequest.cs` |
| `AttachRolePolicyError` | `src/AmazonIam/Errors/AttachRolePolicyError.cs` |

### AttachUserPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `AttachUserPolicy(AttachUserPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, AttachUserPolicyError>> AttachUserPolicyAsResult(AttachUserPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AttachUserPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AttachUserPolicyOperationRequest` | `src/AmazonIam/Requests/Policies/AttachUserPolicyOperationRequest.cs` |
| `ActionAttachUserPolicyRequest` | `src/AmazonIam/Models/ActionAttachUserPolicyRequest.cs` |
| `AttachUserPolicyError` | `src/AmazonIam/Errors/AttachUserPolicyError.cs` |

### CreatePolicy

- **Auth**: `options.Sigv4`
- **Signature**: `CreatePolicy(CreatePolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreatePolicyError>> CreatePolicyAsResult(CreatePolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreatePolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreatePolicyOperationRequest` | `src/AmazonIam/Requests/Policies/CreatePolicyOperationRequest.cs` |
| `ActionCreatePolicyRequest` | `src/AmazonIam/Models/ActionCreatePolicyRequest.cs` |
| `CreatePolicyError` | `src/AmazonIam/Errors/CreatePolicyError.cs` |

### DeletePolicy

- **Auth**: `options.Sigv4`
- **Signature**: `DeletePolicy(DeletePolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeletePolicyError>> DeletePolicyAsResult(DeletePolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeletePolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeletePolicyOperationRequest` | `src/AmazonIam/Requests/Policies/DeletePolicyOperationRequest.cs` |
| `ActionDeletePolicyRequest` | `src/AmazonIam/Models/ActionDeletePolicyRequest.cs` |
| `DeletePolicyError` | `src/AmazonIam/Errors/DeletePolicyError.cs` |

### DetachRolePolicy

- **Auth**: `options.Sigv4`
- **Signature**: `DetachRolePolicy(DetachRolePolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DetachRolePolicyError>> DetachRolePolicyAsResult(DetachRolePolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DetachRolePolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DetachRolePolicyOperationRequest` | `src/AmazonIam/Requests/Policies/DetachRolePolicyOperationRequest.cs` |
| `ActionDetachRolePolicyRequest` | `src/AmazonIam/Models/ActionDetachRolePolicyRequest.cs` |
| `DetachRolePolicyError` | `src/AmazonIam/Errors/DetachRolePolicyError.cs` |

### DetachUserPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `DetachUserPolicy(DetachUserPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DetachUserPolicyError>> DetachUserPolicyAsResult(DetachUserPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DetachUserPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DetachUserPolicyOperationRequest` | `src/AmazonIam/Requests/Policies/DetachUserPolicyOperationRequest.cs` |
| `ActionDetachUserPolicyRequest` | `src/AmazonIam/Models/ActionDetachUserPolicyRequest.cs` |
| `DetachUserPolicyError` | `src/AmazonIam/Errors/DetachUserPolicyError.cs` |

### GetPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `GetPolicy(GetPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetPolicyError>> GetPolicyAsResult(GetPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetPolicyOperationRequest` | `src/AmazonIam/Requests/Policies/GetPolicyOperationRequest.cs` |
| `ActionGetPolicyRequest` | `src/AmazonIam/Models/ActionGetPolicyRequest.cs` |
| `GetPolicyError` | `src/AmazonIam/Errors/GetPolicyError.cs` |

### ListPolicies

- **Auth**: `options.Sigv4`
- **Signature**: `ListPolicies(ListPoliciesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListPoliciesError>> ListPoliciesAsResult(ListPoliciesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListPoliciesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPoliciesOperationRequest` | `src/AmazonIam/Requests/Policies/ListPoliciesOperationRequest.cs` |
| `ActionListPoliciesRequest` | `src/AmazonIam/Models/ActionListPoliciesRequest.cs` |
| `ListPoliciesError` | `src/AmazonIam/Errors/ListPoliciesError.cs` |

### TagPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `TagPolicy(TagPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, TagPolicyError>> TagPolicyAsResult(TagPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<TagPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TagPolicyOperationRequest` | `src/AmazonIam/Requests/Policies/TagPolicyOperationRequest.cs` |
| `ActionTagPolicyRequest` | `src/AmazonIam/Models/ActionTagPolicyRequest.cs` |
| `TagPolicyError` | `src/AmazonIam/Errors/TagPolicyError.cs` |

### UntagPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `UntagPolicy(UntagPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UntagPolicyError>> UntagPolicyAsResult(UntagPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UntagPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UntagPolicyOperationRequest` | `src/AmazonIam/Requests/Policies/UntagPolicyOperationRequest.cs` |
| `ActionUntagPolicyRequest` | `src/AmazonIam/Models/ActionUntagPolicyRequest.cs` |
| `UntagPolicyError` | `src/AmazonIam/Errors/UntagPolicyError.cs` |

