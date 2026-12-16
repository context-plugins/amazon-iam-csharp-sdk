<!-- Generated file — do not edit; regenerated with the SDK. -->

# VirtualMfaDeviceApi — operations

Accessor: `client.VirtualMfaDeviceApi` · Source: `src/AmazonIam/Api/VirtualMfaDeviceApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateVirtualMfaDevice

- **Auth**: `options.Sigv4`
- **Signature**: `CreateVirtualMfaDevice(CreateVirtualMfaDeviceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateVirtualMfaDeviceError>> CreateVirtualMfaDeviceAsResult(CreateVirtualMfaDeviceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateVirtualMfaDeviceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateVirtualMfaDeviceOperationRequest` | `src/AmazonIam/Requests/VirtualMfaDeviceApi/CreateVirtualMfaDeviceOperationRequest.cs` |
| `ActionCreateVirtualMfaDeviceRequest` | `src/AmazonIam/Models/ActionCreateVirtualMfaDeviceRequest.cs` |
| `CreateVirtualMfaDeviceError` | `src/AmazonIam/Errors/CreateVirtualMfaDeviceError.cs` |

### DeleteVirtualMfaDevice

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteVirtualMfaDevice(DeleteVirtualMfaDeviceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteVirtualMfaDeviceError>> DeleteVirtualMfaDeviceAsResult(DeleteVirtualMfaDeviceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteVirtualMfaDeviceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteVirtualMfaDeviceOperationRequest` | `src/AmazonIam/Requests/VirtualMfaDeviceApi/DeleteVirtualMfaDeviceOperationRequest.cs` |
| `ActionDeleteVirtualMfaDeviceRequest` | `src/AmazonIam/Models/ActionDeleteVirtualMfaDeviceRequest.cs` |
| `DeleteVirtualMfaDeviceError` | `src/AmazonIam/Errors/DeleteVirtualMfaDeviceError.cs` |

### ListVirtualMfaDevices

- **Auth**: `options.Sigv4`
- **Signature**: `ListVirtualMfaDevices(ListVirtualMfaDevicesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RawError>> ListVirtualMfaDevicesAsResult(ListVirtualMfaDevicesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListVirtualMfaDevicesOperationRequest` | `src/AmazonIam/Requests/VirtualMfaDeviceApi/ListVirtualMfaDevicesOperationRequest.cs` |
| `ActionListVirtualMfaDevicesRequest` | `src/AmazonIam/Models/ActionListVirtualMfaDevicesRequest.cs` |

