<!-- Generated file — do not edit; regenerated with the SDK. -->

# ServiceLastAccessedDetail — operations

Accessor: `client.ServiceLastAccessedDetail` · Source: `src/AmazonIam/Api/ServiceLastAccessedDetail.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GenerateServiceLastAccessedDetails

- **Auth**: `options.Sigv4`
- **Signature**: `GenerateServiceLastAccessedDetails(GenerateServiceLastAccessedDetailsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GenerateServiceLastAccessedDetailsError>> GenerateServiceLastAccessedDetailsAsResult(GenerateServiceLastAccessedDetailsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GenerateServiceLastAccessedDetailsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GenerateServiceLastAccessedDetailsOperationRequest` | `src/AmazonIam/Requests/ServiceLastAccessedDetail/GenerateServiceLastAccessedDetailsOperationRequest.cs` |
| `ActionGenerateServiceLastAccessedDetailsRequest` | `src/AmazonIam/Models/ActionGenerateServiceLastAccessedDetailsRequest.cs` |
| `GenerateServiceLastAccessedDetailsError` | `src/AmazonIam/Errors/GenerateServiceLastAccessedDetailsError.cs` |

### GetServiceLastAccessedDetails

- **Auth**: `options.Sigv4`
- **Signature**: `GetServiceLastAccessedDetails(GetServiceLastAccessedDetailsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetServiceLastAccessedDetailsError>> GetServiceLastAccessedDetailsAsResult(GetServiceLastAccessedDetailsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetServiceLastAccessedDetailsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetServiceLastAccessedDetailsOperationRequest` | `src/AmazonIam/Requests/ServiceLastAccessedDetail/GetServiceLastAccessedDetailsOperationRequest.cs` |
| `ActionGetServiceLastAccessedDetailsRequest` | `src/AmazonIam/Models/ActionGetServiceLastAccessedDetailsRequest.cs` |
| `GetServiceLastAccessedDetailsError` | `src/AmazonIam/Errors/GetServiceLastAccessedDetailsError.cs` |

### GetServiceLastAccessedDetailsWithEntities

- **Auth**: `options.Sigv4`
- **Signature**: `GetServiceLastAccessedDetailsWithEntities(GetServiceLastAccessedDetailsWithEntitiesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetServiceLastAccessedDetailsWithEntitiesError>> GetServiceLastAccessedDetailsWithEntitiesAsResult(GetServiceLastAccessedDetailsWithEntitiesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetServiceLastAccessedDetailsWithEntitiesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetServiceLastAccessedDetailsWithEntitiesOperationRequest` | `src/AmazonIam/Requests/ServiceLastAccessedDetail/GetServiceLastAccessedDetailsWithEntitiesOperationRequest.cs` |
| `ActionGetServiceLastAccessedDetailsWithEntitiesRequest` | `src/AmazonIam/Models/ActionGetServiceLastAccessedDetailsWithEntitiesRequest.cs` |
| `GetServiceLastAccessedDetailsWithEntitiesError` | `src/AmazonIam/Errors/GetServiceLastAccessedDetailsWithEntitiesError.cs` |

