<!-- Generated file — do not edit; regenerated with the SDK. -->

# AccountPasswordPolicy — operations

Accessor: `client.AccountPasswordPolicy` · Source: `src/AmazonIam/Api/AccountPasswordPolicy.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteAccountPasswordPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteAccountPasswordPolicy(DeleteAccountPasswordPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteAccountPasswordPolicyError>> DeleteAccountPasswordPolicyAsResult(DeleteAccountPasswordPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteAccountPasswordPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteAccountPasswordPolicyRequest` | `src/AmazonIam/Requests/AccountPasswordPolicy/DeleteAccountPasswordPolicyRequest.cs` |
| `ActionDeleteAccountPasswordPolicyRequest` | `src/AmazonIam/Models/ActionDeleteAccountPasswordPolicyRequest.cs` |
| `DeleteAccountPasswordPolicyError` | `src/AmazonIam/Errors/DeleteAccountPasswordPolicyError.cs` |

### GetAccountPasswordPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `GetAccountPasswordPolicy(GetAccountPasswordPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetAccountPasswordPolicyError>> GetAccountPasswordPolicyAsResult(GetAccountPasswordPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetAccountPasswordPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAccountPasswordPolicyRequest` | `src/AmazonIam/Requests/AccountPasswordPolicy/GetAccountPasswordPolicyRequest.cs` |
| `ActionGetAccountPasswordPolicyRequest` | `src/AmazonIam/Models/ActionGetAccountPasswordPolicyRequest.cs` |
| `GetAccountPasswordPolicyError` | `src/AmazonIam/Errors/GetAccountPasswordPolicyError.cs` |

### UpdateAccountPasswordPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateAccountPasswordPolicy(UpdateAccountPasswordPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UpdateAccountPasswordPolicyError>> UpdateAccountPasswordPolicyAsResult(UpdateAccountPasswordPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateAccountPasswordPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateAccountPasswordPolicyOperationRequest` | `src/AmazonIam/Requests/AccountPasswordPolicy/UpdateAccountPasswordPolicyOperationRequest.cs` |
| `ActionUpdateAccountPasswordPolicyRequest` | `src/AmazonIam/Models/ActionUpdateAccountPasswordPolicyRequest.cs` |
| `UpdateAccountPasswordPolicyError` | `src/AmazonIam/Errors/UpdateAccountPasswordPolicyError.cs` |

