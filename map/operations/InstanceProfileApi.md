<!-- Generated file — do not edit; regenerated with the SDK. -->

# InstanceProfileApi — operations

Accessor: `client.InstanceProfileApi` · Source: `src/AmazonIam/Api/InstanceProfileApi.cs` · 7 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateInstanceProfile

- **Auth**: `options.Sigv4`
- **Signature**: `CreateInstanceProfile(CreateInstanceProfileOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateInstanceProfileError>> CreateInstanceProfileAsResult(CreateInstanceProfileOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateInstanceProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateInstanceProfileOperationRequest` | `src/AmazonIam/Requests/InstanceProfileApi/CreateInstanceProfileOperationRequest.cs` |
| `ActionCreateInstanceProfileRequest` | `src/AmazonIam/Models/ActionCreateInstanceProfileRequest.cs` |
| `CreateInstanceProfileError` | `src/AmazonIam/Errors/CreateInstanceProfileError.cs` |

### DeleteInstanceProfile

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteInstanceProfile(DeleteInstanceProfileOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteInstanceProfileError>> DeleteInstanceProfileAsResult(DeleteInstanceProfileOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteInstanceProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteInstanceProfileOperationRequest` | `src/AmazonIam/Requests/InstanceProfileApi/DeleteInstanceProfileOperationRequest.cs` |
| `ActionDeleteInstanceProfileRequest` | `src/AmazonIam/Models/ActionDeleteInstanceProfileRequest.cs` |
| `DeleteInstanceProfileError` | `src/AmazonIam/Errors/DeleteInstanceProfileError.cs` |

### GetInstanceProfile

- **Auth**: `options.Sigv4`
- **Signature**: `GetInstanceProfile(GetInstanceProfileOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetInstanceProfileError>> GetInstanceProfileAsResult(GetInstanceProfileOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetInstanceProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetInstanceProfileOperationRequest` | `src/AmazonIam/Requests/InstanceProfileApi/GetInstanceProfileOperationRequest.cs` |
| `ActionGetInstanceProfileRequest` | `src/AmazonIam/Models/ActionGetInstanceProfileRequest.cs` |
| `GetInstanceProfileError` | `src/AmazonIam/Errors/GetInstanceProfileError.cs` |

### ListInstanceProfiles

- **Auth**: `options.Sigv4`
- **Signature**: `ListInstanceProfiles(ListInstanceProfilesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListInstanceProfilesError>> ListInstanceProfilesAsResult(ListInstanceProfilesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListInstanceProfilesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListInstanceProfilesOperationRequest` | `src/AmazonIam/Requests/InstanceProfileApi/ListInstanceProfilesOperationRequest.cs` |
| `ActionListInstanceProfilesRequest` | `src/AmazonIam/Models/ActionListInstanceProfilesRequest.cs` |
| `ListInstanceProfilesError` | `src/AmazonIam/Errors/ListInstanceProfilesError.cs` |

### ListInstanceProfilesForRole

- **Auth**: `options.Sigv4`
- **Signature**: `ListInstanceProfilesForRole(ListInstanceProfilesForRoleOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListInstanceProfilesForRoleError>> ListInstanceProfilesForRoleAsResult(ListInstanceProfilesForRoleOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListInstanceProfilesForRoleError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListInstanceProfilesForRoleOperationRequest` | `src/AmazonIam/Requests/InstanceProfileApi/ListInstanceProfilesForRoleOperationRequest.cs` |
| `ActionListInstanceProfilesForRoleRequest` | `src/AmazonIam/Models/ActionListInstanceProfilesForRoleRequest.cs` |
| `ListInstanceProfilesForRoleError` | `src/AmazonIam/Errors/ListInstanceProfilesForRoleError.cs` |

### TagInstanceProfile

- **Auth**: `options.Sigv4`
- **Signature**: `TagInstanceProfile(TagInstanceProfileOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, TagInstanceProfileError>> TagInstanceProfileAsResult(TagInstanceProfileOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<TagInstanceProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TagInstanceProfileOperationRequest` | `src/AmazonIam/Requests/InstanceProfileApi/TagInstanceProfileOperationRequest.cs` |
| `ActionTagInstanceProfileRequest` | `src/AmazonIam/Models/ActionTagInstanceProfileRequest.cs` |
| `TagInstanceProfileError` | `src/AmazonIam/Errors/TagInstanceProfileError.cs` |

### UntagInstanceProfile

- **Auth**: `options.Sigv4`
- **Signature**: `UntagInstanceProfile(UntagInstanceProfileOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UntagInstanceProfileError>> UntagInstanceProfileAsResult(UntagInstanceProfileOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UntagInstanceProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UntagInstanceProfileOperationRequest` | `src/AmazonIam/Requests/InstanceProfileApi/UntagInstanceProfileOperationRequest.cs` |
| `ActionUntagInstanceProfileRequest` | `src/AmazonIam/Models/ActionUntagInstanceProfileRequest.cs` |
| `UntagInstanceProfileError` | `src/AmazonIam/Errors/UntagInstanceProfileError.cs` |

