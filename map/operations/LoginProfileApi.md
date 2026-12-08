<!-- Generated file — do not edit; regenerated with the SDK. -->

# LoginProfileApi — operations

Accessor: `client.LoginProfileApi` · Source: `src/AmazonIam/Api/LoginProfileApi.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateLoginProfile

- **Auth**: `options.Sigv4`
- **Signature**: `CreateLoginProfile(CreateLoginProfileOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateLoginProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateLoginProfileOperationRequest` | `src/AmazonIam/Requests/LoginProfileApi/CreateLoginProfileOperationRequest.cs` |
| `ActionCreateLoginProfileRequest` | `src/AmazonIam/Models/ActionCreateLoginProfileRequest.cs` |
| `CreateLoginProfileError` | `src/AmazonIam/Errors/CreateLoginProfileError.cs` |

### DeleteLoginProfile

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteLoginProfile(DeleteLoginProfileOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteLoginProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteLoginProfileOperationRequest` | `src/AmazonIam/Requests/LoginProfileApi/DeleteLoginProfileOperationRequest.cs` |
| `ActionDeleteLoginProfileRequest` | `src/AmazonIam/Models/ActionDeleteLoginProfileRequest.cs` |
| `DeleteLoginProfileError` | `src/AmazonIam/Errors/DeleteLoginProfileError.cs` |

### GetLoginProfile

- **Auth**: `options.Sigv4`
- **Signature**: `GetLoginProfile(GetLoginProfileOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetLoginProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetLoginProfileOperationRequest` | `src/AmazonIam/Requests/LoginProfileApi/GetLoginProfileOperationRequest.cs` |
| `ActionGetLoginProfileRequest` | `src/AmazonIam/Models/ActionGetLoginProfileRequest.cs` |
| `GetLoginProfileError` | `src/AmazonIam/Errors/GetLoginProfileError.cs` |

### UpdateLoginProfile

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateLoginProfile(UpdateLoginProfileOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateLoginProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateLoginProfileOperationRequest` | `src/AmazonIam/Requests/LoginProfileApi/UpdateLoginProfileOperationRequest.cs` |
| `ActionUpdateLoginProfileRequest` | `src/AmazonIam/Models/ActionUpdateLoginProfileRequest.cs` |
| `UpdateLoginProfileError` | `src/AmazonIam/Errors/UpdateLoginProfileError.cs` |

