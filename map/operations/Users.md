<!-- Generated file — do not edit; regenerated with the SDK. -->

# Users — operations

Accessor: `client.Users` · Source: `src/AmazonIam/Api/Users.cs` · 9 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AddUserToGroup2

- **Auth**: `options.Sigv4`
- **Signature**: `AddUserToGroup2(AddUserToGroup2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, AddUserToGroup2Error>> AddUserToGroup2AsResult(AddUserToGroup2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AddUserToGroup2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AddUserToGroup2Request` | `src/AmazonIam/Requests/Users/AddUserToGroup2Request.cs` |
| `ActionAddUserToGroupRequest` | `src/AmazonIam/Models/ActionAddUserToGroupRequest.cs` |
| `AddUserToGroup2Error` | `src/AmazonIam/Errors/AddUserToGroup2Error.cs` |

### CreateUser

- **Auth**: `options.Sigv4`
- **Signature**: `CreateUser(CreateUserOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateUserError>> CreateUserAsResult(CreateUserOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateUserError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateUserOperationRequest` | `src/AmazonIam/Requests/Users/CreateUserOperationRequest.cs` |
| `ActionCreateUserRequest` | `src/AmazonIam/Models/ActionCreateUserRequest.cs` |
| `CreateUserError` | `src/AmazonIam/Errors/CreateUserError.cs` |

### DeleteUser

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteUser(DeleteUserOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteUserError>> DeleteUserAsResult(DeleteUserOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteUserError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteUserOperationRequest` | `src/AmazonIam/Requests/Users/DeleteUserOperationRequest.cs` |
| `ActionDeleteUserRequest` | `src/AmazonIam/Models/ActionDeleteUserRequest.cs` |
| `DeleteUserError` | `src/AmazonIam/Errors/DeleteUserError.cs` |

### GetUser

- **Auth**: `options.Sigv4`
- **Signature**: `GetUser(GetUserOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetUserError>> GetUserAsResult(GetUserOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetUserError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetUserOperationRequest` | `src/AmazonIam/Requests/Users/GetUserOperationRequest.cs` |
| `ActionGetUserRequest` | `src/AmazonIam/Models/ActionGetUserRequest.cs` |
| `GetUserError` | `src/AmazonIam/Errors/GetUserError.cs` |

### ListUsers

- **Auth**: `options.Sigv4`
- **Signature**: `ListUsers(ListUsersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListUsersError>> ListUsersAsResult(ListUsersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListUsersError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListUsersOperationRequest` | `src/AmazonIam/Requests/Users/ListUsersOperationRequest.cs` |
| `ActionListUsersRequest` | `src/AmazonIam/Models/ActionListUsersRequest.cs` |
| `ListUsersError` | `src/AmazonIam/Errors/ListUsersError.cs` |

### RemoveUserFromGroup2

- **Auth**: `options.Sigv4`
- **Signature**: `RemoveUserFromGroup2(RemoveUserFromGroup2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RemoveUserFromGroup2Error>> RemoveUserFromGroup2AsResult(RemoveUserFromGroup2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RemoveUserFromGroup2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RemoveUserFromGroup2Request` | `src/AmazonIam/Requests/Users/RemoveUserFromGroup2Request.cs` |
| `ActionRemoveUserFromGroupRequest` | `src/AmazonIam/Models/ActionRemoveUserFromGroupRequest.cs` |
| `RemoveUserFromGroup2Error` | `src/AmazonIam/Errors/RemoveUserFromGroup2Error.cs` |

### TagUser

- **Auth**: `options.Sigv4`
- **Signature**: `TagUser(TagUserOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, TagUserError>> TagUserAsResult(TagUserOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<TagUserError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TagUserOperationRequest` | `src/AmazonIam/Requests/Users/TagUserOperationRequest.cs` |
| `ActionTagUserRequest` | `src/AmazonIam/Models/ActionTagUserRequest.cs` |
| `TagUserError` | `src/AmazonIam/Errors/TagUserError.cs` |

### UntagUser

- **Auth**: `options.Sigv4`
- **Signature**: `UntagUser(UntagUserOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UntagUserError>> UntagUserAsResult(UntagUserOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UntagUserError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UntagUserOperationRequest` | `src/AmazonIam/Requests/Users/UntagUserOperationRequest.cs` |
| `ActionUntagUserRequest` | `src/AmazonIam/Models/ActionUntagUserRequest.cs` |
| `UntagUserError` | `src/AmazonIam/Errors/UntagUserError.cs` |

### UpdateUser

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateUser(UpdateUserOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UpdateUserError>> UpdateUserAsResult(UpdateUserOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateUserError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateUserOperationRequest` | `src/AmazonIam/Requests/Users/UpdateUserOperationRequest.cs` |
| `ActionUpdateUserRequest` | `src/AmazonIam/Models/ActionUpdateUserRequest.cs` |
| `UpdateUserError` | `src/AmazonIam/Errors/UpdateUserError.cs` |

