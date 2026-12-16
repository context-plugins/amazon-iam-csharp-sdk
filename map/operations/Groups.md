<!-- Generated file — do not edit; regenerated with the SDK. -->

# Groups — operations

Accessor: `client.Groups` · Source: `src/AmazonIam/Api/Groups.cs` · 8 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AddUserToGroup

- **Auth**: `options.Sigv4`
- **Signature**: `AddUserToGroup(AddUserToGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, AddUserToGroupError>> AddUserToGroupAsResult(AddUserToGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AddUserToGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AddUserToGroupOperationRequest` | `src/AmazonIam/Requests/Groups/AddUserToGroupOperationRequest.cs` |
| `ActionAddUserToGroupRequest` | `src/AmazonIam/Models/ActionAddUserToGroupRequest.cs` |
| `AddUserToGroupError` | `src/AmazonIam/Errors/AddUserToGroupError.cs` |

### CreateGroup

- **Auth**: `options.Sigv4`
- **Signature**: `CreateGroup(CreateGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateGroupError>> CreateGroupAsResult(CreateGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateGroupOperationRequest` | `src/AmazonIam/Requests/Groups/CreateGroupOperationRequest.cs` |
| `ActionCreateGroupRequest` | `src/AmazonIam/Models/ActionCreateGroupRequest.cs` |
| `CreateGroupError` | `src/AmazonIam/Errors/CreateGroupError.cs` |

### DeleteGroup

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteGroup(DeleteGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteGroupError>> DeleteGroupAsResult(DeleteGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteGroupOperationRequest` | `src/AmazonIam/Requests/Groups/DeleteGroupOperationRequest.cs` |
| `ActionDeleteGroupRequest` | `src/AmazonIam/Models/ActionDeleteGroupRequest.cs` |
| `DeleteGroupError` | `src/AmazonIam/Errors/DeleteGroupError.cs` |

### GetGroup

- **Auth**: `options.Sigv4`
- **Signature**: `GetGroup(GetGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetGroupError>> GetGroupAsResult(GetGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetGroupOperationRequest` | `src/AmazonIam/Requests/Groups/GetGroupOperationRequest.cs` |
| `ActionGetGroupRequest` | `src/AmazonIam/Models/ActionGetGroupRequest.cs` |
| `GetGroupError` | `src/AmazonIam/Errors/GetGroupError.cs` |

### ListGroups

- **Auth**: `options.Sigv4`
- **Signature**: `ListGroups(ListGroupsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListGroupsError>> ListGroupsAsResult(ListGroupsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListGroupsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListGroupsOperationRequest` | `src/AmazonIam/Requests/Groups/ListGroupsOperationRequest.cs` |
| `ActionListGroupsRequest` | `src/AmazonIam/Models/ActionListGroupsRequest.cs` |
| `ListGroupsError` | `src/AmazonIam/Errors/ListGroupsError.cs` |

### ListGroupsForUser

- **Auth**: `options.Sigv4`
- **Signature**: `ListGroupsForUser(ListGroupsForUserOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListGroupsForUserError>> ListGroupsForUserAsResult(ListGroupsForUserOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListGroupsForUserError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListGroupsForUserOperationRequest` | `src/AmazonIam/Requests/Groups/ListGroupsForUserOperationRequest.cs` |
| `ActionListGroupsForUserRequest` | `src/AmazonIam/Models/ActionListGroupsForUserRequest.cs` |
| `ListGroupsForUserError` | `src/AmazonIam/Errors/ListGroupsForUserError.cs` |

### RemoveUserFromGroup

- **Auth**: `options.Sigv4`
- **Signature**: `RemoveUserFromGroup(RemoveUserFromGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RemoveUserFromGroupError>> RemoveUserFromGroupAsResult(RemoveUserFromGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RemoveUserFromGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RemoveUserFromGroupOperationRequest` | `src/AmazonIam/Requests/Groups/RemoveUserFromGroupOperationRequest.cs` |
| `ActionRemoveUserFromGroupRequest` | `src/AmazonIam/Models/ActionRemoveUserFromGroupRequest.cs` |
| `RemoveUserFromGroupError` | `src/AmazonIam/Errors/RemoveUserFromGroupError.cs` |

### UpdateGroup

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateGroup(UpdateGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UpdateGroupError>> UpdateGroupAsResult(UpdateGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateGroupOperationRequest` | `src/AmazonIam/Requests/Groups/UpdateGroupOperationRequest.cs` |
| `ActionUpdateGroupRequest` | `src/AmazonIam/Models/ActionUpdateGroupRequest.cs` |
| `UpdateGroupError` | `src/AmazonIam/Errors/UpdateGroupError.cs` |

