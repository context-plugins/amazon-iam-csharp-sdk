<!-- Generated file — do not edit; regenerated with the SDK. -->

# Roles — operations

Accessor: `client.Roles` · Source: `src/AmazonIam/Api/Roles.cs` · 10 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AddRoleToInstanceProfile

- **Auth**: `options.Sigv4`
- **Signature**: `AddRoleToInstanceProfile(AddRoleToInstanceProfileOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, AddRoleToInstanceProfileError>> AddRoleToInstanceProfileAsResult(AddRoleToInstanceProfileOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AddRoleToInstanceProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AddRoleToInstanceProfileOperationRequest` | `src/AmazonIam/Requests/Roles/AddRoleToInstanceProfileOperationRequest.cs` |
| `ActionAddRoleToInstanceProfileRequest` | `src/AmazonIam/Models/ActionAddRoleToInstanceProfileRequest.cs` |
| `AddRoleToInstanceProfileError` | `src/AmazonIam/Errors/AddRoleToInstanceProfileError.cs` |

### AssumeRole2

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `AssumeRole2(AssumeRole2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, AssumeRole2Error>> AssumeRole2AsResult(AssumeRole2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AssumeRole2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AssumeRole2Request` | `src/AmazonIam/Requests/Roles/AssumeRole2Request.cs` |
| `ActionAssumeRoleRequest` | `src/AmazonIam/Models/ActionAssumeRoleRequest.cs` |
| `AssumeRole2Error` | `src/AmazonIam/Errors/AssumeRole2Error.cs` |

### CreateRole

- **Auth**: `options.Sigv4`
- **Signature**: `CreateRole(CreateRoleOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateRoleError>> CreateRoleAsResult(CreateRoleOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateRoleError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateRoleOperationRequest` | `src/AmazonIam/Requests/Roles/CreateRoleOperationRequest.cs` |
| `ActionCreateRoleRequest` | `src/AmazonIam/Models/ActionCreateRoleRequest.cs` |
| `CreateRoleError` | `src/AmazonIam/Errors/CreateRoleError.cs` |

### DeleteRole

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteRole(DeleteRoleOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteRoleError>> DeleteRoleAsResult(DeleteRoleOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteRoleError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteRoleOperationRequest` | `src/AmazonIam/Requests/Roles/DeleteRoleOperationRequest.cs` |
| `ActionDeleteRoleRequest` | `src/AmazonIam/Models/ActionDeleteRoleRequest.cs` |
| `DeleteRoleError` | `src/AmazonIam/Errors/DeleteRoleError.cs` |

### GetRole

- **Auth**: `options.Sigv4`
- **Signature**: `GetRole(GetRoleOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetRoleError>> GetRoleAsResult(GetRoleOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetRoleError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetRoleOperationRequest` | `src/AmazonIam/Requests/Roles/GetRoleOperationRequest.cs` |
| `ActionGetRoleRequest` | `src/AmazonIam/Models/ActionGetRoleRequest.cs` |
| `GetRoleError` | `src/AmazonIam/Errors/GetRoleError.cs` |

### ListRoles

- **Auth**: `options.Sigv4`
- **Signature**: `ListRoles(ListRolesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListRolesError>> ListRolesAsResult(ListRolesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListRolesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListRolesOperationRequest` | `src/AmazonIam/Requests/Roles/ListRolesOperationRequest.cs` |
| `ActionListRolesRequest` | `src/AmazonIam/Models/ActionListRolesRequest.cs` |
| `ListRolesError` | `src/AmazonIam/Errors/ListRolesError.cs` |

### RemoveRoleFromInstanceProfile

- **Auth**: `options.Sigv4`
- **Signature**: `RemoveRoleFromInstanceProfile(RemoveRoleFromInstanceProfileOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RemoveRoleFromInstanceProfileError>> RemoveRoleFromInstanceProfileAsResult(RemoveRoleFromInstanceProfileOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RemoveRoleFromInstanceProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RemoveRoleFromInstanceProfileOperationRequest` | `src/AmazonIam/Requests/Roles/RemoveRoleFromInstanceProfileOperationRequest.cs` |
| `ActionRemoveRoleFromInstanceProfileRequest` | `src/AmazonIam/Models/ActionRemoveRoleFromInstanceProfileRequest.cs` |
| `RemoveRoleFromInstanceProfileError` | `src/AmazonIam/Errors/RemoveRoleFromInstanceProfileError.cs` |

### TagRole

- **Auth**: `options.Sigv4`
- **Signature**: `TagRole(TagRoleOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, TagRoleError>> TagRoleAsResult(TagRoleOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<TagRoleError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TagRoleOperationRequest` | `src/AmazonIam/Requests/Roles/TagRoleOperationRequest.cs` |
| `ActionTagRoleRequest` | `src/AmazonIam/Models/ActionTagRoleRequest.cs` |
| `TagRoleError` | `src/AmazonIam/Errors/TagRoleError.cs` |

### UntagRole

- **Auth**: `options.Sigv4`
- **Signature**: `UntagRole(UntagRoleOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UntagRoleError>> UntagRoleAsResult(UntagRoleOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UntagRoleError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UntagRoleOperationRequest` | `src/AmazonIam/Requests/Roles/UntagRoleOperationRequest.cs` |
| `ActionUntagRoleRequest` | `src/AmazonIam/Models/ActionUntagRoleRequest.cs` |
| `UntagRoleError` | `src/AmazonIam/Errors/UntagRoleError.cs` |

### UpdateRole

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateRole(UpdateRoleOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UpdateRoleError>> UpdateRoleAsResult(UpdateRoleOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateRoleError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateRoleOperationRequest` | `src/AmazonIam/Requests/Roles/UpdateRoleOperationRequest.cs` |
| `ActionUpdateRoleRequest` | `src/AmazonIam/Models/ActionUpdateRoleRequest.cs` |
| `UpdateRoleError` | `src/AmazonIam/Errors/UpdateRoleError.cs` |

