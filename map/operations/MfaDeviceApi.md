<!-- Generated file — do not edit; regenerated with the SDK. -->

# MfaDeviceApi — operations

Accessor: `client.MfaDeviceApi` · Source: `src/AmazonIam/Api/MfaDeviceApi.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### EnableMfaDevice

- **Auth**: `options.Sigv4`
- **Signature**: `EnableMfaDevice(EnableMfaDeviceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, EnableMfaDeviceError>> EnableMfaDeviceAsResult(EnableMfaDeviceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<EnableMfaDeviceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [403, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `EnableMfaDeviceOperationRequest` | `src/AmazonIam/Requests/MfaDeviceApi/EnableMfaDeviceOperationRequest.cs` |
| `ActionEnableMfaDeviceRequest` | `src/AmazonIam/Models/ActionEnableMfaDeviceRequest.cs` |
| `EnableMfaDeviceError` | `src/AmazonIam/Errors/EnableMfaDeviceError.cs` |

### GetMfaDevice

- **Auth**: `options.Sigv4`
- **Signature**: `GetMfaDevice(GetMfaDeviceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetMfaDeviceError>> GetMfaDeviceAsResult(GetMfaDeviceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetMfaDeviceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetMfaDeviceOperationRequest` | `src/AmazonIam/Requests/MfaDeviceApi/GetMfaDeviceOperationRequest.cs` |
| `ActionGetMfaDeviceRequest` | `src/AmazonIam/Models/ActionGetMfaDeviceRequest.cs` |
| `GetMfaDeviceError` | `src/AmazonIam/Errors/GetMfaDeviceError.cs` |

### ListMfaDevices

- **Auth**: `options.Sigv4`
- **Signature**: `ListMfaDevices(ListMfaDevicesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListMfaDevicesError>> ListMfaDevicesAsResult(ListMfaDevicesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListMfaDevicesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListMfaDevicesOperationRequest` | `src/AmazonIam/Requests/MfaDeviceApi/ListMfaDevicesOperationRequest.cs` |
| `ActionListMfaDevicesRequest` | `src/AmazonIam/Models/ActionListMfaDevicesRequest.cs` |
| `ListMfaDevicesError` | `src/AmazonIam/Errors/ListMfaDevicesError.cs` |

### TagMfaDevice

- **Auth**: `options.Sigv4`
- **Signature**: `TagMfaDevice(TagMfaDeviceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, TagMfaDeviceError>> TagMfaDeviceAsResult(TagMfaDeviceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<TagMfaDeviceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TagMfaDeviceOperationRequest` | `src/AmazonIam/Requests/MfaDeviceApi/TagMfaDeviceOperationRequest.cs` |
| `ActionTagMfaDeviceRequest` | `src/AmazonIam/Models/ActionTagMfaDeviceRequest.cs` |
| `TagMfaDeviceError` | `src/AmazonIam/Errors/TagMfaDeviceError.cs` |

### UntagMfaDevice

- **Auth**: `options.Sigv4`
- **Signature**: `UntagMfaDevice(UntagMfaDeviceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UntagMfaDeviceError>> UntagMfaDeviceAsResult(UntagMfaDeviceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UntagMfaDeviceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UntagMfaDeviceOperationRequest` | `src/AmazonIam/Requests/MfaDeviceApi/UntagMfaDeviceOperationRequest.cs` |
| `ActionUntagMfaDeviceRequest` | `src/AmazonIam/Models/ActionUntagMfaDeviceRequest.cs` |
| `UntagMfaDeviceError` | `src/AmazonIam/Errors/UntagMfaDeviceError.cs` |

