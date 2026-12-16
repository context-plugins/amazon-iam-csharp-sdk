<!-- Generated file — do not edit; regenerated with the SDK. -->

# ServiceSpecificCredentialApi — operations

Accessor: `client.ServiceSpecificCredentialApi` · Source: `src/AmazonIam/Api/ServiceSpecificCredentialApi.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateServiceSpecificCredential

- **Auth**: `options.Sigv4`
- **Signature**: `CreateServiceSpecificCredential(CreateServiceSpecificCredentialOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateServiceSpecificCredentialError>> CreateServiceSpecificCredentialAsResult(CreateServiceSpecificCredentialOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateServiceSpecificCredentialError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404, 409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateServiceSpecificCredentialOperationRequest` | `src/AmazonIam/Requests/ServiceSpecificCredentialApi/CreateServiceSpecificCredentialOperationRequest.cs` |
| `ActionCreateServiceSpecificCredentialRequest` | `src/AmazonIam/Models/ActionCreateServiceSpecificCredentialRequest.cs` |
| `CreateServiceSpecificCredentialError` | `src/AmazonIam/Errors/CreateServiceSpecificCredentialError.cs` |

### DeleteServiceSpecificCredential

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteServiceSpecificCredential(DeleteServiceSpecificCredentialOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteServiceSpecificCredentialError>> DeleteServiceSpecificCredentialAsResult(DeleteServiceSpecificCredentialOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteServiceSpecificCredentialError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteServiceSpecificCredentialOperationRequest` | `src/AmazonIam/Requests/ServiceSpecificCredentialApi/DeleteServiceSpecificCredentialOperationRequest.cs` |
| `ActionDeleteServiceSpecificCredentialRequest` | `src/AmazonIam/Models/ActionDeleteServiceSpecificCredentialRequest.cs` |
| `DeleteServiceSpecificCredentialError` | `src/AmazonIam/Errors/DeleteServiceSpecificCredentialError.cs` |

### ListServiceSpecificCredentials

- **Auth**: `options.Sigv4`
- **Signature**: `ListServiceSpecificCredentials(ListServiceSpecificCredentialsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListServiceSpecificCredentialsError>> ListServiceSpecificCredentialsAsResult(ListServiceSpecificCredentialsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListServiceSpecificCredentialsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListServiceSpecificCredentialsOperationRequest` | `src/AmazonIam/Requests/ServiceSpecificCredentialApi/ListServiceSpecificCredentialsOperationRequest.cs` |
| `ActionListServiceSpecificCredentialsRequest` | `src/AmazonIam/Models/ActionListServiceSpecificCredentialsRequest.cs` |
| `ListServiceSpecificCredentialsError` | `src/AmazonIam/Errors/ListServiceSpecificCredentialsError.cs` |

### ResetServiceSpecificCredential

- **Auth**: `options.Sigv4`
- **Signature**: `ResetServiceSpecificCredential(ResetServiceSpecificCredentialOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ResetServiceSpecificCredentialError>> ResetServiceSpecificCredentialAsResult(ResetServiceSpecificCredentialOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ResetServiceSpecificCredentialError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ResetServiceSpecificCredentialOperationRequest` | `src/AmazonIam/Requests/ServiceSpecificCredentialApi/ResetServiceSpecificCredentialOperationRequest.cs` |
| `ActionResetServiceSpecificCredentialRequest` | `src/AmazonIam/Models/ActionResetServiceSpecificCredentialRequest.cs` |
| `ResetServiceSpecificCredentialError` | `src/AmazonIam/Errors/ResetServiceSpecificCredentialError.cs` |

### UpdateServiceSpecificCredential

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateServiceSpecificCredential(UpdateServiceSpecificCredentialOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UpdateServiceSpecificCredentialError>> UpdateServiceSpecificCredentialAsResult(UpdateServiceSpecificCredentialOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateServiceSpecificCredentialError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateServiceSpecificCredentialOperationRequest` | `src/AmazonIam/Requests/ServiceSpecificCredentialApi/UpdateServiceSpecificCredentialOperationRequest.cs` |
| `ActionUpdateServiceSpecificCredentialRequest` | `src/AmazonIam/Models/ActionUpdateServiceSpecificCredentialRequest.cs` |
| `UpdateServiceSpecificCredentialError` | `src/AmazonIam/Errors/UpdateServiceSpecificCredentialError.cs` |

