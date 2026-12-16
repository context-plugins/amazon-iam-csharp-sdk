<!-- Generated file — do not edit; regenerated with the SDK. -->

# SamlProvider — operations

Accessor: `client.SamlProvider` · Source: `src/AmazonIam/Api/SamlProvider.cs` · 7 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateSamlProvider

- **Auth**: `options.Sigv4`
- **Signature**: `CreateSamlProvider(CreateSamlProviderOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateSamlProviderError>> CreateSamlProviderAsResult(CreateSamlProviderOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateSamlProviderError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateSamlProviderOperationRequest` | `src/AmazonIam/Requests/SamlProvider/CreateSamlProviderOperationRequest.cs` |
| `ActionCreateSamlProviderRequest` | `src/AmazonIam/Models/ActionCreateSamlProviderRequest.cs` |
| `CreateSamlProviderError` | `src/AmazonIam/Errors/CreateSamlProviderError.cs` |

### DeleteSamlProvider

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteSamlProvider(DeleteSamlProviderOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteSamlProviderError>> DeleteSamlProviderAsResult(DeleteSamlProviderOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteSamlProviderError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteSamlProviderOperationRequest` | `src/AmazonIam/Requests/SamlProvider/DeleteSamlProviderOperationRequest.cs` |
| `ActionDeleteSamlProviderRequest` | `src/AmazonIam/Models/ActionDeleteSamlProviderRequest.cs` |
| `DeleteSamlProviderError` | `src/AmazonIam/Errors/DeleteSamlProviderError.cs` |

### GetSamlProvider

- **Auth**: `options.Sigv4`
- **Signature**: `GetSamlProvider(GetSamlProviderOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetSamlProviderError>> GetSamlProviderAsResult(GetSamlProviderOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetSamlProviderError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetSamlProviderOperationRequest` | `src/AmazonIam/Requests/SamlProvider/GetSamlProviderOperationRequest.cs` |
| `ActionGetSamlProviderRequest` | `src/AmazonIam/Models/ActionGetSamlProviderRequest.cs` |
| `GetSamlProviderError` | `src/AmazonIam/Errors/GetSamlProviderError.cs` |

### ListSamlProviders

- **Auth**: `options.Sigv4`
- **Signature**: `ListSamlProviders(ListSamlProvidersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListSamlProvidersError>> ListSamlProvidersAsResult(ListSamlProvidersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListSamlProvidersError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListSamlProvidersRequest` | `src/AmazonIam/Requests/SamlProvider/ListSamlProvidersRequest.cs` |
| `ActionListSamlProvidersRequest` | `src/AmazonIam/Models/ActionListSamlProvidersRequest.cs` |
| `ListSamlProvidersError` | `src/AmazonIam/Errors/ListSamlProvidersError.cs` |

### TagSamlProvider

- **Auth**: `options.Sigv4`
- **Signature**: `TagSamlProvider(TagSamlProviderOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, TagSamlProviderError>> TagSamlProviderAsResult(TagSamlProviderOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<TagSamlProviderError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TagSamlProviderOperationRequest` | `src/AmazonIam/Requests/SamlProvider/TagSamlProviderOperationRequest.cs` |
| `ActionTagSamlProviderRequest` | `src/AmazonIam/Models/ActionTagSamlProviderRequest.cs` |
| `TagSamlProviderError` | `src/AmazonIam/Errors/TagSamlProviderError.cs` |

### UntagSamlProvider

- **Auth**: `options.Sigv4`
- **Signature**: `UntagSamlProvider(UntagSamlProviderOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UntagSamlProviderError>> UntagSamlProviderAsResult(UntagSamlProviderOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UntagSamlProviderError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UntagSamlProviderOperationRequest` | `src/AmazonIam/Requests/SamlProvider/UntagSamlProviderOperationRequest.cs` |
| `ActionUntagSamlProviderRequest` | `src/AmazonIam/Models/ActionUntagSamlProviderRequest.cs` |
| `UntagSamlProviderError` | `src/AmazonIam/Errors/UntagSamlProviderError.cs` |

### UpdateSamlProvider

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateSamlProvider(UpdateSamlProviderOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UpdateSamlProviderError>> UpdateSamlProviderAsResult(UpdateSamlProviderOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateSamlProviderError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateSamlProviderOperationRequest` | `src/AmazonIam/Requests/SamlProvider/UpdateSamlProviderOperationRequest.cs` |
| `ActionUpdateSamlProviderRequest` | `src/AmazonIam/Models/ActionUpdateSamlProviderRequest.cs` |
| `UpdateSamlProviderError` | `src/AmazonIam/Errors/UpdateSamlProviderError.cs` |

