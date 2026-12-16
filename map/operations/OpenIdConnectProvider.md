<!-- Generated file — do not edit; regenerated with the SDK. -->

# OpenIdConnectProvider — operations

Accessor: `client.OpenIdConnectProvider` · Source: `src/AmazonIam/Api/OpenIdConnectProvider.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateOpenIdConnectProvider

- **Auth**: `options.Sigv4`
- **Signature**: `CreateOpenIdConnectProvider(CreateOpenIdConnectProviderOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateOpenIdConnectProviderError>> CreateOpenIdConnectProviderAsResult(CreateOpenIdConnectProviderOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateOpenIdConnectProviderError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateOpenIdConnectProviderOperationRequest` | `src/AmazonIam/Requests/OpenIdConnectProvider/CreateOpenIdConnectProviderOperationRequest.cs` |
| `ActionCreateOpenIdConnectProviderRequest` | `src/AmazonIam/Models/ActionCreateOpenIdConnectProviderRequest.cs` |
| `CreateOpenIdConnectProviderError` | `src/AmazonIam/Errors/CreateOpenIdConnectProviderError.cs` |

### DeleteOpenIdConnectProvider

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteOpenIdConnectProvider(DeleteOpenIdConnectProviderOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteOpenIdConnectProviderError>> DeleteOpenIdConnectProviderAsResult(DeleteOpenIdConnectProviderOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteOpenIdConnectProviderError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteOpenIdConnectProviderOperationRequest` | `src/AmazonIam/Requests/OpenIdConnectProvider/DeleteOpenIdConnectProviderOperationRequest.cs` |
| `ActionDeleteOpenIdConnectProviderRequest` | `src/AmazonIam/Models/ActionDeleteOpenIdConnectProviderRequest.cs` |
| `DeleteOpenIdConnectProviderError` | `src/AmazonIam/Errors/DeleteOpenIdConnectProviderError.cs` |

### GetOpenIdConnectProvider

- **Auth**: `options.Sigv4`
- **Signature**: `GetOpenIdConnectProvider(GetOpenIdConnectProviderOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetOpenIdConnectProviderError>> GetOpenIdConnectProviderAsResult(GetOpenIdConnectProviderOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetOpenIdConnectProviderError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetOpenIdConnectProviderOperationRequest` | `src/AmazonIam/Requests/OpenIdConnectProvider/GetOpenIdConnectProviderOperationRequest.cs` |
| `ActionGetOpenIdConnectProviderRequest` | `src/AmazonIam/Models/ActionGetOpenIdConnectProviderRequest.cs` |
| `GetOpenIdConnectProviderError` | `src/AmazonIam/Errors/GetOpenIdConnectProviderError.cs` |

### ListOpenIdConnectProviders

- **Auth**: `options.Sigv4`
- **Signature**: `ListOpenIdConnectProviders(ListOpenIdConnectProvidersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListOpenIdConnectProvidersError>> ListOpenIdConnectProvidersAsResult(ListOpenIdConnectProvidersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListOpenIdConnectProvidersError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListOpenIdConnectProvidersRequest` | `src/AmazonIam/Requests/OpenIdConnectProvider/ListOpenIdConnectProvidersRequest.cs` |
| `ActionListOpenIdConnectProvidersRequest` | `src/AmazonIam/Models/ActionListOpenIdConnectProvidersRequest.cs` |
| `ListOpenIdConnectProvidersError` | `src/AmazonIam/Errors/ListOpenIdConnectProvidersError.cs` |

### TagOpenIdConnectProvider

- **Auth**: `options.Sigv4`
- **Signature**: `TagOpenIdConnectProvider(TagOpenIdConnectProviderOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, TagOpenIdConnectProviderError>> TagOpenIdConnectProviderAsResult(TagOpenIdConnectProviderOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<TagOpenIdConnectProviderError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TagOpenIdConnectProviderOperationRequest` | `src/AmazonIam/Requests/OpenIdConnectProvider/TagOpenIdConnectProviderOperationRequest.cs` |
| `ActionTagOpenIdConnectProviderRequest` | `src/AmazonIam/Models/ActionTagOpenIdConnectProviderRequest.cs` |
| `TagOpenIdConnectProviderError` | `src/AmazonIam/Errors/TagOpenIdConnectProviderError.cs` |

### UntagOpenIdConnectProvider

- **Auth**: `options.Sigv4`
- **Signature**: `UntagOpenIdConnectProvider(UntagOpenIdConnectProviderOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UntagOpenIdConnectProviderError>> UntagOpenIdConnectProviderAsResult(UntagOpenIdConnectProviderOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UntagOpenIdConnectProviderError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UntagOpenIdConnectProviderOperationRequest` | `src/AmazonIam/Requests/OpenIdConnectProvider/UntagOpenIdConnectProviderOperationRequest.cs` |
| `ActionUntagOpenIdConnectProviderRequest` | `src/AmazonIam/Models/ActionUntagOpenIdConnectProviderRequest.cs` |
| `UntagOpenIdConnectProviderError` | `src/AmazonIam/Errors/UntagOpenIdConnectProviderError.cs` |

