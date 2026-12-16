<!-- Generated file — do not edit; regenerated with the SDK. -->

# Operations — operations

Accessor: `client.Operations` · Source: `src/AmazonIam/Api/Operations.cs` · 87 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AcquireRole

- **Auth**: `options.Sigv4`
- **Signature**: `AcquireRole(AcquireRoleOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, AcquireRoleError>> AcquireRoleAsResult(AcquireRoleOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AcquireRoleError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AcquireRoleOperationRequest` | `src/AmazonIam/Requests/Operations/AcquireRoleOperationRequest.cs` |
| `ActionAcquireRoleRequest` | `src/AmazonIam/Models/ActionAcquireRoleRequest.cs` |
| `AcquireRoleError` | `src/AmazonIam/Errors/AcquireRoleError.cs` |

### AddClientIdToOpenIdConnectProvider

- **Auth**: `options.Sigv4`
- **Signature**: `AddClientIdToOpenIdConnectProvider(AddClientIdToOpenIdConnectProviderOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, AddClientIdToOpenIdConnectProviderError>> AddClientIdToOpenIdConnectProviderAsResult(AddClientIdToOpenIdConnectProviderOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AddClientIdToOpenIdConnectProviderError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AddClientIdToOpenIdConnectProviderOperationRequest` | `src/AmazonIam/Requests/Operations/AddClientIdToOpenIdConnectProviderOperationRequest.cs` |
| `ActionAddClientIdToOpenIdConnectProviderRequest` | `src/AmazonIam/Models/ActionAddClientIdToOpenIdConnectProviderRequest.cs` |
| `AddClientIdToOpenIdConnectProviderError` | `src/AmazonIam/Errors/AddClientIdToOpenIdConnectProviderError.cs` |

### AssumeRole

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `AssumeRole(AssumeRoleOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, AssumeRoleError>> AssumeRoleAsResult(AssumeRoleOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AssumeRoleError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AssumeRoleOperationRequest` | `src/AmazonIam/Requests/Operations/AssumeRoleOperationRequest.cs` |
| `ActionAssumeRoleRequest` | `src/AmazonIam/Models/ActionAssumeRoleRequest.cs` |
| `AssumeRoleError` | `src/AmazonIam/Errors/AssumeRoleError.cs` |

### AssumeRoleWithSaml

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `AssumeRoleWithSaml(AssumeRoleWithSamlOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, AssumeRoleWithSamlError>> AssumeRoleWithSamlAsResult(AssumeRoleWithSamlOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AssumeRoleWithSamlError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AssumeRoleWithSamlOperationRequest` | `src/AmazonIam/Requests/Operations/AssumeRoleWithSamlOperationRequest.cs` |
| `ActionAssumeRoleWithSamlRequest` | `src/AmazonIam/Models/ActionAssumeRoleWithSamlRequest.cs` |
| `AssumeRoleWithSamlError` | `src/AmazonIam/Errors/AssumeRoleWithSamlError.cs` |

### AssumeRoleWithWebIdentity

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `AssumeRoleWithWebIdentity(AssumeRoleWithWebIdentityOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, AssumeRoleWithWebIdentityError>> AssumeRoleWithWebIdentityAsResult(AssumeRoleWithWebIdentityOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AssumeRoleWithWebIdentityError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AssumeRoleWithWebIdentityOperationRequest` | `src/AmazonIam/Requests/Operations/AssumeRoleWithWebIdentityOperationRequest.cs` |
| `ActionAssumeRoleWithWebIdentityRequest` | `src/AmazonIam/Models/ActionAssumeRoleWithWebIdentityRequest.cs` |
| `AssumeRoleWithWebIdentityError` | `src/AmazonIam/Errors/AssumeRoleWithWebIdentityError.cs` |

### AssumeRoot

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `AssumeRoot(AssumeRootOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, AssumeRootError>> AssumeRootAsResult(AssumeRootOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AssumeRootError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AssumeRootOperationRequest` | `src/AmazonIam/Requests/Operations/AssumeRootOperationRequest.cs` |
| `ActionAssumeRootRequest` | `src/AmazonIam/Models/ActionAssumeRootRequest.cs` |
| `AssumeRootError` | `src/AmazonIam/Errors/AssumeRootError.cs` |

### ChangePassword

- **Auth**: `options.Sigv4`
- **Signature**: `ChangePassword(ChangePasswordOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ChangePasswordError>> ChangePasswordAsResult(ChangePasswordOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ChangePasswordError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ChangePasswordOperationRequest` | `src/AmazonIam/Requests/Operations/ChangePasswordOperationRequest.cs` |
| `ActionChangePasswordRequest` | `src/AmazonIam/Models/ActionChangePasswordRequest.cs` |
| `ChangePasswordError` | `src/AmazonIam/Errors/ChangePasswordError.cs` |

### CreateAccountAlias

- **Auth**: `options.Sigv4`
- **Signature**: `CreateAccountAlias(CreateAccountAliasOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateAccountAliasError>> CreateAccountAliasAsResult(CreateAccountAliasOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateAccountAliasError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateAccountAliasOperationRequest` | `src/AmazonIam/Requests/Operations/CreateAccountAliasOperationRequest.cs` |
| `ActionCreateAccountAliasRequest` | `src/AmazonIam/Models/ActionCreateAccountAliasRequest.cs` |
| `CreateAccountAliasError` | `src/AmazonIam/Errors/CreateAccountAliasError.cs` |

### CreateProfile

- **Server group**: `DefaultAwsIdentityAndAccessManagementCrlApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateProfile(CreateProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ProfileDetailResponse`
- **Result**: `Task<ApiResult<ProfileDetailResponse, CreateProfileError>> CreateProfileAsResult(CreateProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateProfileRequest` | `src/AmazonIam/Requests/Operations/CreateProfileRequest.cs` |
| `ProfilesRequest` | `src/AmazonIam/Models/ProfilesRequest.cs` |
| `ProfileDetailResponse` | `src/AmazonIam/Models/ProfileDetailResponse.cs` |
| `CreateProfileError` | `src/AmazonIam/Errors/CreateProfileError.cs` |
| `ValidationExceptionModel` | `src/AmazonIam/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonIam/Models/AccessDeniedException.cs` |
| `ServiceUnavailableException` | `src/AmazonIam/Models/ServiceUnavailableException.cs` |

### CreateServiceLinkedRole

- **Auth**: `options.Sigv4`
- **Signature**: `CreateServiceLinkedRole(CreateServiceLinkedRoleOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateServiceLinkedRoleError>> CreateServiceLinkedRoleAsResult(CreateServiceLinkedRoleOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateServiceLinkedRoleError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateServiceLinkedRoleOperationRequest` | `src/AmazonIam/Requests/Operations/CreateServiceLinkedRoleOperationRequest.cs` |
| `ActionCreateServiceLinkedRoleRequest` | `src/AmazonIam/Models/ActionCreateServiceLinkedRoleRequest.cs` |
| `CreateServiceLinkedRoleError` | `src/AmazonIam/Errors/CreateServiceLinkedRoleError.cs` |

### CreateTrustAnchor

- **Server group**: `DefaultAwsIdentityAndAccessManagementCrlApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateTrustAnchor(CreateTrustAnchorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `TrustAnchorDetailResponse`
- **Result**: `Task<ApiResult<TrustAnchorDetailResponse, CreateTrustAnchorError>> CreateTrustAnchorAsResult(CreateTrustAnchorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateTrustAnchorError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateTrustAnchorRequest` | `src/AmazonIam/Requests/Operations/CreateTrustAnchorRequest.cs` |
| `TrustanchorsRequest` | `src/AmazonIam/Models/TrustanchorsRequest.cs` |
| `TrustAnchorDetailResponse` | `src/AmazonIam/Models/TrustAnchorDetailResponse.cs` |
| `CreateTrustAnchorError` | `src/AmazonIam/Errors/CreateTrustAnchorError.cs` |
| `ValidationExceptionModel` | `src/AmazonIam/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonIam/Models/AccessDeniedException.cs` |
| `ServiceUnavailableException` | `src/AmazonIam/Models/ServiceUnavailableException.cs` |

### DeactivateMfaDevice

- **Auth**: `options.Sigv4`
- **Signature**: `DeactivateMfaDevice(DeactivateMfaDeviceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeactivateMfaDeviceError>> DeactivateMfaDeviceAsResult(DeactivateMfaDeviceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeactivateMfaDeviceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeactivateMfaDeviceOperationRequest` | `src/AmazonIam/Requests/Operations/DeactivateMfaDeviceOperationRequest.cs` |
| `ActionDeactivateMfaDeviceRequest` | `src/AmazonIam/Models/ActionDeactivateMfaDeviceRequest.cs` |
| `DeactivateMfaDeviceError` | `src/AmazonIam/Errors/DeactivateMfaDeviceError.cs` |

### DecodeAuthorizationMessage

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `DecodeAuthorizationMessage(DecodeAuthorizationMessageOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DecodeAuthorizationMessageError>> DecodeAuthorizationMessageAsResult(DecodeAuthorizationMessageOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DecodeAuthorizationMessageError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DecodeAuthorizationMessageOperationRequest` | `src/AmazonIam/Requests/Operations/DecodeAuthorizationMessageOperationRequest.cs` |
| `ActionDecodeAuthorizationMessageRequest` | `src/AmazonIam/Models/ActionDecodeAuthorizationMessageRequest.cs` |
| `DecodeAuthorizationMessageError` | `src/AmazonIam/Errors/DecodeAuthorizationMessageError.cs` |

### DeleteAccountAlias

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteAccountAlias(DeleteAccountAliasOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteAccountAliasError>> DeleteAccountAliasAsResult(DeleteAccountAliasOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteAccountAliasError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteAccountAliasOperationRequest` | `src/AmazonIam/Requests/Operations/DeleteAccountAliasOperationRequest.cs` |
| `ActionDeleteAccountAliasRequest` | `src/AmazonIam/Models/ActionDeleteAccountAliasRequest.cs` |
| `DeleteAccountAliasError` | `src/AmazonIam/Errors/DeleteAccountAliasError.cs` |

### DeleteAttributeMapping

- **Server group**: `DefaultAwsIdentityAndAccessManagementCrlApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteAttributeMapping(DeleteAttributeMappingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProfileId`, `CertificateField`
- **Query params (wire ← C#)**: `certificateField` ← `CertificateField`, `specifiers` ← `Specifiers`
- **Returns**: `DeleteAttributeMappingResponse`
- **Result**: `Task<ApiResult<DeleteAttributeMappingResponse, DeleteAttributeMappingError>> DeleteAttributeMappingAsResult(DeleteAttributeMappingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteAttributeMappingError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteAttributeMappingRequest` | `src/AmazonIam/Requests/Operations/DeleteAttributeMappingRequest.cs` |
| `DeleteAttributeMappingResponse` | `src/AmazonIam/Models/DeleteAttributeMappingResponse.cs` |
| `DeleteAttributeMappingError` | `src/AmazonIam/Errors/DeleteAttributeMappingError.cs` |
| `ValidationExceptionModel` | `src/AmazonIam/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonIam/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIam/Models/ResourceNotFoundException.cs` |
| `ServiceUnavailableException` | `src/AmazonIam/Models/ServiceUnavailableException.cs` |

### DeleteRolePermissionsBoundary

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteRolePermissionsBoundary(DeleteRolePermissionsBoundaryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteRolePermissionsBoundaryError>> DeleteRolePermissionsBoundaryAsResult(DeleteRolePermissionsBoundaryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteRolePermissionsBoundaryError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteRolePermissionsBoundaryOperationRequest` | `src/AmazonIam/Requests/Operations/DeleteRolePermissionsBoundaryOperationRequest.cs` |
| `ActionDeleteRolePermissionsBoundaryRequest` | `src/AmazonIam/Models/ActionDeleteRolePermissionsBoundaryRequest.cs` |
| `DeleteRolePermissionsBoundaryError` | `src/AmazonIam/Errors/DeleteRolePermissionsBoundaryError.cs` |

### DeleteServiceLinkedRole

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteServiceLinkedRole(DeleteServiceLinkedRoleOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteServiceLinkedRoleError>> DeleteServiceLinkedRoleAsResult(DeleteServiceLinkedRoleOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteServiceLinkedRoleError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteServiceLinkedRoleOperationRequest` | `src/AmazonIam/Requests/Operations/DeleteServiceLinkedRoleOperationRequest.cs` |
| `ActionDeleteServiceLinkedRoleRequest` | `src/AmazonIam/Models/ActionDeleteServiceLinkedRoleRequest.cs` |
| `DeleteServiceLinkedRoleError` | `src/AmazonIam/Errors/DeleteServiceLinkedRoleError.cs` |

### DeleteUserPermissionsBoundary

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteUserPermissionsBoundary(DeleteUserPermissionsBoundaryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteUserPermissionsBoundaryError>> DeleteUserPermissionsBoundaryAsResult(DeleteUserPermissionsBoundaryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteUserPermissionsBoundaryError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteUserPermissionsBoundaryOperationRequest` | `src/AmazonIam/Requests/Operations/DeleteUserPermissionsBoundaryOperationRequest.cs` |
| `ActionDeleteUserPermissionsBoundaryRequest` | `src/AmazonIam/Models/ActionDeleteUserPermissionsBoundaryRequest.cs` |
| `DeleteUserPermissionsBoundaryError` | `src/AmazonIam/Errors/DeleteUserPermissionsBoundaryError.cs` |

### DisableOrganizationsRootCredentialsManagement

- **Auth**: `options.Sigv4`
- **Signature**: `DisableOrganizationsRootCredentialsManagement(DisableOrganizationsRootCredentialsManagementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DisableOrganizationsRootCredentialsManagementError>> DisableOrganizationsRootCredentialsManagementAsResult(DisableOrganizationsRootCredentialsManagementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DisableOrganizationsRootCredentialsManagementError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisableOrganizationsRootCredentialsManagementRequest` | `src/AmazonIam/Requests/Operations/DisableOrganizationsRootCredentialsManagementRequest.cs` |
| `ActionDisableOrganizationsRootCredentialsManagementRequest` | `src/AmazonIam/Models/ActionDisableOrganizationsRootCredentialsManagementRequest.cs` |
| `DisableOrganizationsRootCredentialsManagementError` | `src/AmazonIam/Errors/DisableOrganizationsRootCredentialsManagementError.cs` |

### DisableOrganizationsRootSessions

- **Auth**: `options.Sigv4`
- **Signature**: `DisableOrganizationsRootSessions(DisableOrganizationsRootSessionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DisableOrganizationsRootSessionsError>> DisableOrganizationsRootSessionsAsResult(DisableOrganizationsRootSessionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DisableOrganizationsRootSessionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisableOrganizationsRootSessionsRequest` | `src/AmazonIam/Requests/Operations/DisableOrganizationsRootSessionsRequest.cs` |
| `ActionDisableOrganizationsRootSessionsRequest` | `src/AmazonIam/Models/ActionDisableOrganizationsRootSessionsRequest.cs` |
| `DisableOrganizationsRootSessionsError` | `src/AmazonIam/Errors/DisableOrganizationsRootSessionsError.cs` |

### DisableOutboundWebIdentityFederation

- **Auth**: `options.Sigv4`
- **Signature**: `DisableOutboundWebIdentityFederation(DisableOutboundWebIdentityFederationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DisableOutboundWebIdentityFederationError>> DisableOutboundWebIdentityFederationAsResult(DisableOutboundWebIdentityFederationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DisableOutboundWebIdentityFederationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisableOutboundWebIdentityFederationRequest` | `src/AmazonIam/Requests/Operations/DisableOutboundWebIdentityFederationRequest.cs` |
| `ActionDisableOutboundWebIdentityFederationRequest` | `src/AmazonIam/Models/ActionDisableOutboundWebIdentityFederationRequest.cs` |
| `DisableOutboundWebIdentityFederationError` | `src/AmazonIam/Errors/DisableOutboundWebIdentityFederationError.cs` |

### EnableOrganizationsRootCredentialsManagement

- **Auth**: `options.Sigv4`
- **Signature**: `EnableOrganizationsRootCredentialsManagement(EnableOrganizationsRootCredentialsManagementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, EnableOrganizationsRootCredentialsManagementError>> EnableOrganizationsRootCredentialsManagementAsResult(EnableOrganizationsRootCredentialsManagementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<EnableOrganizationsRootCredentialsManagementError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `EnableOrganizationsRootCredentialsManagementRequest` | `src/AmazonIam/Requests/Operations/EnableOrganizationsRootCredentialsManagementRequest.cs` |
| `ActionEnableOrganizationsRootCredentialsManagementRequest` | `src/AmazonIam/Models/ActionEnableOrganizationsRootCredentialsManagementRequest.cs` |
| `EnableOrganizationsRootCredentialsManagementError` | `src/AmazonIam/Errors/EnableOrganizationsRootCredentialsManagementError.cs` |

### EnableOrganizationsRootSessions

- **Auth**: `options.Sigv4`
- **Signature**: `EnableOrganizationsRootSessions(EnableOrganizationsRootSessionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, EnableOrganizationsRootSessionsError>> EnableOrganizationsRootSessionsAsResult(EnableOrganizationsRootSessionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<EnableOrganizationsRootSessionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `EnableOrganizationsRootSessionsRequest` | `src/AmazonIam/Requests/Operations/EnableOrganizationsRootSessionsRequest.cs` |
| `ActionEnableOrganizationsRootSessionsRequest` | `src/AmazonIam/Models/ActionEnableOrganizationsRootSessionsRequest.cs` |
| `EnableOrganizationsRootSessionsError` | `src/AmazonIam/Errors/EnableOrganizationsRootSessionsError.cs` |

### EnableOutboundWebIdentityFederation

- **Auth**: `options.Sigv4`
- **Signature**: `EnableOutboundWebIdentityFederation(EnableOutboundWebIdentityFederationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, EnableOutboundWebIdentityFederationError>> EnableOutboundWebIdentityFederationAsResult(EnableOutboundWebIdentityFederationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<EnableOutboundWebIdentityFederationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `EnableOutboundWebIdentityFederationRequest` | `src/AmazonIam/Requests/Operations/EnableOutboundWebIdentityFederationRequest.cs` |
| `ActionEnableOutboundWebIdentityFederationRequest` | `src/AmazonIam/Models/ActionEnableOutboundWebIdentityFederationRequest.cs` |
| `EnableOutboundWebIdentityFederationError` | `src/AmazonIam/Errors/EnableOutboundWebIdentityFederationError.cs` |

### GenerateCredentialReport

- **Auth**: `options.Sigv4`
- **Signature**: `GenerateCredentialReport(GenerateCredentialReportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GenerateCredentialReportError>> GenerateCredentialReportAsResult(GenerateCredentialReportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GenerateCredentialReportError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GenerateCredentialReportRequest` | `src/AmazonIam/Requests/Operations/GenerateCredentialReportRequest.cs` |
| `ActionGenerateCredentialReportRequest` | `src/AmazonIam/Models/ActionGenerateCredentialReportRequest.cs` |
| `GenerateCredentialReportError` | `src/AmazonIam/Errors/GenerateCredentialReportError.cs` |

### GenerateOrganizationsAccessReport

- **Auth**: `options.Sigv4`
- **Signature**: `GenerateOrganizationsAccessReport(GenerateOrganizationsAccessReportOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GenerateOrganizationsAccessReportError>> GenerateOrganizationsAccessReportAsResult(GenerateOrganizationsAccessReportOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GenerateOrganizationsAccessReportError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GenerateOrganizationsAccessReportOperationRequest` | `src/AmazonIam/Requests/Operations/GenerateOrganizationsAccessReportOperationRequest.cs` |
| `ActionGenerateOrganizationsAccessReportRequest` | `src/AmazonIam/Models/ActionGenerateOrganizationsAccessReportRequest.cs` |
| `GenerateOrganizationsAccessReportError` | `src/AmazonIam/Errors/GenerateOrganizationsAccessReportError.cs` |

### GetAccessKeyInfo

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetAccessKeyInfo(GetAccessKeyInfoOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RawError>> GetAccessKeyInfoAsResult(GetAccessKeyInfoOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetAccessKeyInfoOperationRequest` | `src/AmazonIam/Requests/Operations/GetAccessKeyInfoOperationRequest.cs` |
| `ActionGetAccessKeyInfoRequest` | `src/AmazonIam/Models/ActionGetAccessKeyInfoRequest.cs` |

### GetAccessKeyLastUsed

- **Auth**: `options.Sigv4`
- **Signature**: `GetAccessKeyLastUsed(GetAccessKeyLastUsedOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RawError>> GetAccessKeyLastUsedAsResult(GetAccessKeyLastUsedOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetAccessKeyLastUsedOperationRequest` | `src/AmazonIam/Requests/Operations/GetAccessKeyLastUsedOperationRequest.cs` |
| `ActionGetAccessKeyLastUsedRequest` | `src/AmazonIam/Models/ActionGetAccessKeyLastUsedRequest.cs` |

### GetAccountAuthorizationDetails

- **Auth**: `options.Sigv4`
- **Signature**: `GetAccountAuthorizationDetails(GetAccountAuthorizationDetailsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetAccountAuthorizationDetailsError>> GetAccountAuthorizationDetailsAsResult(GetAccountAuthorizationDetailsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetAccountAuthorizationDetailsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAccountAuthorizationDetailsOperationRequest` | `src/AmazonIam/Requests/Operations/GetAccountAuthorizationDetailsOperationRequest.cs` |
| `ActionGetAccountAuthorizationDetailsRequest` | `src/AmazonIam/Models/ActionGetAccountAuthorizationDetailsRequest.cs` |
| `GetAccountAuthorizationDetailsError` | `src/AmazonIam/Errors/GetAccountAuthorizationDetailsError.cs` |

### GetAccountProperties

- **Auth**: `options.Sigv4`
- **Signature**: `GetAccountProperties(GetAccountPropertiesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetAccountPropertiesError>> GetAccountPropertiesAsResult(GetAccountPropertiesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetAccountPropertiesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAccountPropertiesRequest` | `src/AmazonIam/Requests/Operations/GetAccountPropertiesRequest.cs` |
| `ActionGetAccountPropertiesRequest` | `src/AmazonIam/Models/ActionGetAccountPropertiesRequest.cs` |
| `GetAccountPropertiesError` | `src/AmazonIam/Errors/GetAccountPropertiesError.cs` |

### GetAccountSummary

- **Auth**: `options.Sigv4`
- **Signature**: `GetAccountSummary(GetAccountSummaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetAccountSummaryError>> GetAccountSummaryAsResult(GetAccountSummaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetAccountSummaryError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAccountSummaryRequest` | `src/AmazonIam/Requests/Operations/GetAccountSummaryRequest.cs` |
| `ActionGetAccountSummaryRequest` | `src/AmazonIam/Models/ActionGetAccountSummaryRequest.cs` |
| `GetAccountSummaryError` | `src/AmazonIam/Errors/GetAccountSummaryError.cs` |

### GetCallerIdentity

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetCallerIdentity(GetCallerIdentityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RawError>> GetCallerIdentityAsResult(GetCallerIdentityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetCallerIdentityRequest` | `src/AmazonIam/Requests/Operations/GetCallerIdentityRequest.cs` |
| `ActionGetCallerIdentityRequest` | `src/AmazonIam/Models/ActionGetCallerIdentityRequest.cs` |

### GetContextKeysForCustomPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `GetContextKeysForCustomPolicy(GetContextKeysForCustomPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetContextKeysForCustomPolicyError>> GetContextKeysForCustomPolicyAsResult(GetContextKeysForCustomPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetContextKeysForCustomPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetContextKeysForCustomPolicyOperationRequest` | `src/AmazonIam/Requests/Operations/GetContextKeysForCustomPolicyOperationRequest.cs` |
| `ActionGetContextKeysForCustomPolicyRequest` | `src/AmazonIam/Models/ActionGetContextKeysForCustomPolicyRequest.cs` |
| `GetContextKeysForCustomPolicyError` | `src/AmazonIam/Errors/GetContextKeysForCustomPolicyError.cs` |

### GetContextKeysForPrincipalPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `GetContextKeysForPrincipalPolicy(GetContextKeysForPrincipalPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetContextKeysForPrincipalPolicyError>> GetContextKeysForPrincipalPolicyAsResult(GetContextKeysForPrincipalPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetContextKeysForPrincipalPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetContextKeysForPrincipalPolicyOperationRequest` | `src/AmazonIam/Requests/Operations/GetContextKeysForPrincipalPolicyOperationRequest.cs` |
| `ActionGetContextKeysForPrincipalPolicyRequest` | `src/AmazonIam/Models/ActionGetContextKeysForPrincipalPolicyRequest.cs` |
| `GetContextKeysForPrincipalPolicyError` | `src/AmazonIam/Errors/GetContextKeysForPrincipalPolicyError.cs` |

### GetCredentialReport

- **Auth**: `options.Sigv4`
- **Signature**: `GetCredentialReport(GetCredentialReportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetCredentialReportError>> GetCredentialReportAsResult(GetCredentialReportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetCredentialReportError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404, 410, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCredentialReportRequest` | `src/AmazonIam/Requests/Operations/GetCredentialReportRequest.cs` |
| `ActionGetCredentialReportRequest` | `src/AmazonIam/Models/ActionGetCredentialReportRequest.cs` |
| `GetCredentialReportError` | `src/AmazonIam/Errors/GetCredentialReportError.cs` |

### GetDelegatedAccessToken

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetDelegatedAccessToken(GetDelegatedAccessTokenOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetDelegatedAccessTokenError>> GetDelegatedAccessTokenAsResult(GetDelegatedAccessTokenOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetDelegatedAccessTokenError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetDelegatedAccessTokenOperationRequest` | `src/AmazonIam/Requests/Operations/GetDelegatedAccessTokenOperationRequest.cs` |
| `ActionGetDelegatedAccessTokenRequest` | `src/AmazonIam/Models/ActionGetDelegatedAccessTokenRequest.cs` |
| `GetDelegatedAccessTokenError` | `src/AmazonIam/Errors/GetDelegatedAccessTokenError.cs` |

### GetFederationToken

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetFederationToken(GetFederationTokenOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetFederationTokenError>> GetFederationTokenAsResult(GetFederationTokenOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetFederationTokenError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetFederationTokenOperationRequest` | `src/AmazonIam/Requests/Operations/GetFederationTokenOperationRequest.cs` |
| `ActionGetFederationTokenRequest` | `src/AmazonIam/Models/ActionGetFederationTokenRequest.cs` |
| `GetFederationTokenError` | `src/AmazonIam/Errors/GetFederationTokenError.cs` |

### GetHumanReadableSummary

- **Auth**: `options.Sigv4`
- **Signature**: `GetHumanReadableSummary(GetHumanReadableSummaryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetHumanReadableSummaryError>> GetHumanReadableSummaryAsResult(GetHumanReadableSummaryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetHumanReadableSummaryError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHumanReadableSummaryOperationRequest` | `src/AmazonIam/Requests/Operations/GetHumanReadableSummaryOperationRequest.cs` |
| `ActionGetHumanReadableSummaryRequest` | `src/AmazonIam/Models/ActionGetHumanReadableSummaryRequest.cs` |
| `GetHumanReadableSummaryError` | `src/AmazonIam/Errors/GetHumanReadableSummaryError.cs` |

### GetOrganizationsAccessReport

- **Auth**: `options.Sigv4`
- **Signature**: `GetOrganizationsAccessReport(GetOrganizationsAccessReportOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetOrganizationsAccessReportError>> GetOrganizationsAccessReportAsResult(GetOrganizationsAccessReportOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetOrganizationsAccessReportError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetOrganizationsAccessReportOperationRequest` | `src/AmazonIam/Requests/Operations/GetOrganizationsAccessReportOperationRequest.cs` |
| `ActionGetOrganizationsAccessReportRequest` | `src/AmazonIam/Models/ActionGetOrganizationsAccessReportRequest.cs` |
| `GetOrganizationsAccessReportError` | `src/AmazonIam/Errors/GetOrganizationsAccessReportError.cs` |

### GetOutboundWebIdentityFederationInfo

- **Auth**: `options.Sigv4`
- **Signature**: `GetOutboundWebIdentityFederationInfo(GetOutboundWebIdentityFederationInfoRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetOutboundWebIdentityFederationInfoError>> GetOutboundWebIdentityFederationInfoAsResult(GetOutboundWebIdentityFederationInfoRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetOutboundWebIdentityFederationInfoError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetOutboundWebIdentityFederationInfoRequest` | `src/AmazonIam/Requests/Operations/GetOutboundWebIdentityFederationInfoRequest.cs` |
| `ActionGetOutboundWebIdentityFederationInfoRequest` | `src/AmazonIam/Models/ActionGetOutboundWebIdentityFederationInfoRequest.cs` |
| `GetOutboundWebIdentityFederationInfoError` | `src/AmazonIam/Errors/GetOutboundWebIdentityFederationInfoError.cs` |

### GetRoleTemplateVersion

- **Auth**: `options.Sigv4`
- **Signature**: `GetRoleTemplateVersion(GetRoleTemplateVersionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetRoleTemplateVersionError>> GetRoleTemplateVersionAsResult(GetRoleTemplateVersionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetRoleTemplateVersionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetRoleTemplateVersionOperationRequest` | `src/AmazonIam/Requests/Operations/GetRoleTemplateVersionOperationRequest.cs` |
| `ActionGetRoleTemplateVersionRequest` | `src/AmazonIam/Models/ActionGetRoleTemplateVersionRequest.cs` |
| `GetRoleTemplateVersionError` | `src/AmazonIam/Errors/GetRoleTemplateVersionError.cs` |

### GetServiceLinkedRoleDeletionStatus

- **Auth**: `options.Sigv4`
- **Signature**: `GetServiceLinkedRoleDeletionStatus(GetServiceLinkedRoleDeletionStatusOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetServiceLinkedRoleDeletionStatusError>> GetServiceLinkedRoleDeletionStatusAsResult(GetServiceLinkedRoleDeletionStatusOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetServiceLinkedRoleDeletionStatusError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetServiceLinkedRoleDeletionStatusOperationRequest` | `src/AmazonIam/Requests/Operations/GetServiceLinkedRoleDeletionStatusOperationRequest.cs` |
| `ActionGetServiceLinkedRoleDeletionStatusRequest` | `src/AmazonIam/Models/ActionGetServiceLinkedRoleDeletionStatusRequest.cs` |
| `GetServiceLinkedRoleDeletionStatusError` | `src/AmazonIam/Errors/GetServiceLinkedRoleDeletionStatusError.cs` |

### GetSessionToken

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetSessionToken(GetSessionTokenOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetSessionTokenError>> GetSessionTokenAsResult(GetSessionTokenOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetSessionTokenError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetSessionTokenOperationRequest` | `src/AmazonIam/Requests/Operations/GetSessionTokenOperationRequest.cs` |
| `ActionGetSessionTokenRequest` | `src/AmazonIam/Models/ActionGetSessionTokenRequest.cs` |
| `GetSessionTokenError` | `src/AmazonIam/Errors/GetSessionTokenError.cs` |

### GetSubject

- **Server group**: `DefaultAwsIdentityAndAccessManagementCrlApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetSubject(GetSubjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SubjectId`
- **Returns**: `SubjectDetailResponse`
- **Result**: `Task<ApiResult<SubjectDetailResponse, GetSubjectError>> GetSubjectAsResult(GetSubjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetSubjectError>` — **Case A (typed)**
- **Error accessors**: `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetSubjectRequest` | `src/AmazonIam/Requests/Operations/GetSubjectRequest.cs` |
| `SubjectDetailResponse` | `src/AmazonIam/Models/SubjectDetailResponse.cs` |
| `GetSubjectError` | `src/AmazonIam/Errors/GetSubjectError.cs` |
| `AccessDeniedException` | `src/AmazonIam/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIam/Models/ResourceNotFoundException.cs` |
| `ServiceUnavailableException` | `src/AmazonIam/Models/ServiceUnavailableException.cs` |

### GetWebIdentityToken

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetWebIdentityToken(GetWebIdentityTokenOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetWebIdentityTokenError>> GetWebIdentityTokenAsResult(GetWebIdentityTokenOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetWebIdentityTokenError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetWebIdentityTokenOperationRequest` | `src/AmazonIam/Requests/Operations/GetWebIdentityTokenOperationRequest.cs` |
| `ActionGetWebIdentityTokenRequest` | `src/AmazonIam/Models/ActionGetWebIdentityTokenRequest.cs` |
| `GetWebIdentityTokenError` | `src/AmazonIam/Errors/GetWebIdentityTokenError.cs` |

### ImportCrl2

- **Server group**: `DefaultAwsIdentityAndAccessManagementCrlApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ImportCrl2(ImportCrl2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CrlDetailResponse`
- **Result**: `Task<ApiResult<CrlDetailResponse, ImportCrl2Error>> ImportCrl2AsResult(ImportCrl2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ImportCrl2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ImportCrl2Request` | `src/AmazonIam/Requests/Operations/ImportCrl2Request.cs` |
| `CrlsRequest` | `src/AmazonIam/Models/CrlsRequest.cs` |
| `CrlDetailResponse` | `src/AmazonIam/Models/CrlDetailResponse.cs` |
| `ImportCrl2Error` | `src/AmazonIam/Errors/ImportCrl2Error.cs` |
| `ValidationExceptionModel` | `src/AmazonIam/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonIam/Models/AccessDeniedException.cs` |
| `ServiceUnavailableException` | `src/AmazonIam/Models/ServiceUnavailableException.cs` |

### ListAccountAliases

- **Auth**: `options.Sigv4`
- **Signature**: `ListAccountAliases(ListAccountAliasesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListAccountAliasesError>> ListAccountAliasesAsResult(ListAccountAliasesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListAccountAliasesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAccountAliasesOperationRequest` | `src/AmazonIam/Requests/Operations/ListAccountAliasesOperationRequest.cs` |
| `ActionListAccountAliasesRequest` | `src/AmazonIam/Models/ActionListAccountAliasesRequest.cs` |
| `ListAccountAliasesError` | `src/AmazonIam/Errors/ListAccountAliasesError.cs` |

### ListAttachedGroupPolicies

- **Auth**: `options.Sigv4`
- **Signature**: `ListAttachedGroupPolicies(ListAttachedGroupPoliciesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListAttachedGroupPoliciesError>> ListAttachedGroupPoliciesAsResult(ListAttachedGroupPoliciesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListAttachedGroupPoliciesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAttachedGroupPoliciesOperationRequest` | `src/AmazonIam/Requests/Operations/ListAttachedGroupPoliciesOperationRequest.cs` |
| `ActionListAttachedGroupPoliciesRequest` | `src/AmazonIam/Models/ActionListAttachedGroupPoliciesRequest.cs` |
| `ListAttachedGroupPoliciesError` | `src/AmazonIam/Errors/ListAttachedGroupPoliciesError.cs` |

### ListAttachedRolePolicies

- **Auth**: `options.Sigv4`
- **Signature**: `ListAttachedRolePolicies(ListAttachedRolePoliciesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListAttachedRolePoliciesError>> ListAttachedRolePoliciesAsResult(ListAttachedRolePoliciesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListAttachedRolePoliciesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAttachedRolePoliciesOperationRequest` | `src/AmazonIam/Requests/Operations/ListAttachedRolePoliciesOperationRequest.cs` |
| `ActionListAttachedRolePoliciesRequest` | `src/AmazonIam/Models/ActionListAttachedRolePoliciesRequest.cs` |
| `ListAttachedRolePoliciesError` | `src/AmazonIam/Errors/ListAttachedRolePoliciesError.cs` |

### ListAttachedUserPolicies

- **Auth**: `options.Sigv4`
- **Signature**: `ListAttachedUserPolicies(ListAttachedUserPoliciesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListAttachedUserPoliciesError>> ListAttachedUserPoliciesAsResult(ListAttachedUserPoliciesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListAttachedUserPoliciesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAttachedUserPoliciesOperationRequest` | `src/AmazonIam/Requests/Operations/ListAttachedUserPoliciesOperationRequest.cs` |
| `ActionListAttachedUserPoliciesRequest` | `src/AmazonIam/Models/ActionListAttachedUserPoliciesRequest.cs` |
| `ListAttachedUserPoliciesError` | `src/AmazonIam/Errors/ListAttachedUserPoliciesError.cs` |

### ListCrls2

- **Server group**: `DefaultAwsIdentityAndAccessManagementCrlApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListCrls2(ListCrls2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `pageSize` ← `PageSize`
- **Returns**: `ListCrlsResponse`
- **Result**: `Task<ApiResult<ListCrlsResponse, ListCrls2Error>> ListCrls2AsResult(ListCrls2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListCrls2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListCrls2Request` | `src/AmazonIam/Requests/Operations/ListCrls2Request.cs` |
| `ListCrlsResponse` | `src/AmazonIam/Models/ListCrlsResponse.cs` |
| `ListCrls2Error` | `src/AmazonIam/Errors/ListCrls2Error.cs` |
| `ValidationExceptionModel` | `src/AmazonIam/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonIam/Models/AccessDeniedException.cs` |
| `ServiceUnavailableException` | `src/AmazonIam/Models/ServiceUnavailableException.cs` |

### ListEntitiesForPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `ListEntitiesForPolicy(ListEntitiesForPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListEntitiesForPolicyError>> ListEntitiesForPolicyAsResult(ListEntitiesForPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListEntitiesForPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListEntitiesForPolicyOperationRequest` | `src/AmazonIam/Requests/Operations/ListEntitiesForPolicyOperationRequest.cs` |
| `ActionListEntitiesForPolicyRequest` | `src/AmazonIam/Models/ActionListEntitiesForPolicyRequest.cs` |
| `ListEntitiesForPolicyError` | `src/AmazonIam/Errors/ListEntitiesForPolicyError.cs` |

### ListInstanceProfileTags

- **Auth**: `options.Sigv4`
- **Signature**: `ListInstanceProfileTags(ListInstanceProfileTagsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListInstanceProfileTagsError>> ListInstanceProfileTagsAsResult(ListInstanceProfileTagsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListInstanceProfileTagsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListInstanceProfileTagsOperationRequest` | `src/AmazonIam/Requests/Operations/ListInstanceProfileTagsOperationRequest.cs` |
| `ActionListInstanceProfileTagsRequest` | `src/AmazonIam/Models/ActionListInstanceProfileTagsRequest.cs` |
| `ListInstanceProfileTagsError` | `src/AmazonIam/Errors/ListInstanceProfileTagsError.cs` |

### ListMfaDeviceTags

- **Auth**: `options.Sigv4`
- **Signature**: `ListMfaDeviceTags(ListMfaDeviceTagsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListMfaDeviceTagsError>> ListMfaDeviceTagsAsResult(ListMfaDeviceTagsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListMfaDeviceTagsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListMfaDeviceTagsOperationRequest` | `src/AmazonIam/Requests/Operations/ListMfaDeviceTagsOperationRequest.cs` |
| `ActionListMfaDeviceTagsRequest` | `src/AmazonIam/Models/ActionListMfaDeviceTagsRequest.cs` |
| `ListMfaDeviceTagsError` | `src/AmazonIam/Errors/ListMfaDeviceTagsError.cs` |

### ListOpenIdConnectProviderTags

- **Auth**: `options.Sigv4`
- **Signature**: `ListOpenIdConnectProviderTags(ListOpenIdConnectProviderTagsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListOpenIdConnectProviderTagsError>> ListOpenIdConnectProviderTagsAsResult(ListOpenIdConnectProviderTagsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListOpenIdConnectProviderTagsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListOpenIdConnectProviderTagsOperationRequest` | `src/AmazonIam/Requests/Operations/ListOpenIdConnectProviderTagsOperationRequest.cs` |
| `ActionListOpenIdConnectProviderTagsRequest` | `src/AmazonIam/Models/ActionListOpenIdConnectProviderTagsRequest.cs` |
| `ListOpenIdConnectProviderTagsError` | `src/AmazonIam/Errors/ListOpenIdConnectProviderTagsError.cs` |

### ListOrganizationsFeatures

- **Auth**: `options.Sigv4`
- **Signature**: `ListOrganizationsFeatures(ListOrganizationsFeaturesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListOrganizationsFeaturesError>> ListOrganizationsFeaturesAsResult(ListOrganizationsFeaturesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListOrganizationsFeaturesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListOrganizationsFeaturesRequest` | `src/AmazonIam/Requests/Operations/ListOrganizationsFeaturesRequest.cs` |
| `ActionListOrganizationsFeaturesRequest` | `src/AmazonIam/Models/ActionListOrganizationsFeaturesRequest.cs` |
| `ListOrganizationsFeaturesError` | `src/AmazonIam/Errors/ListOrganizationsFeaturesError.cs` |

### ListPoliciesGrantingServiceAccess

- **Auth**: `options.Sigv4`
- **Signature**: `ListPoliciesGrantingServiceAccess(ListPoliciesGrantingServiceAccessOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListPoliciesGrantingServiceAccessError>> ListPoliciesGrantingServiceAccessAsResult(ListPoliciesGrantingServiceAccessOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListPoliciesGrantingServiceAccessError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPoliciesGrantingServiceAccessOperationRequest` | `src/AmazonIam/Requests/Operations/ListPoliciesGrantingServiceAccessOperationRequest.cs` |
| `ActionListPoliciesGrantingServiceAccessRequest` | `src/AmazonIam/Models/ActionListPoliciesGrantingServiceAccessRequest.cs` |
| `ListPoliciesGrantingServiceAccessError` | `src/AmazonIam/Errors/ListPoliciesGrantingServiceAccessError.cs` |

### ListPolicyTags

- **Auth**: `options.Sigv4`
- **Signature**: `ListPolicyTags(ListPolicyTagsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListPolicyTagsError>> ListPolicyTagsAsResult(ListPolicyTagsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListPolicyTagsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPolicyTagsOperationRequest` | `src/AmazonIam/Requests/Operations/ListPolicyTagsOperationRequest.cs` |
| `ActionListPolicyTagsRequest` | `src/AmazonIam/Models/ActionListPolicyTagsRequest.cs` |
| `ListPolicyTagsError` | `src/AmazonIam/Errors/ListPolicyTagsError.cs` |

### ListProfiles

- **Server group**: `DefaultAwsIdentityAndAccessManagementCrlApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListProfiles(ListProfilesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `pageSize` ← `PageSize`
- **Returns**: `ListProfilesResponse`
- **Result**: `Task<ApiResult<ListProfilesResponse, ListProfilesError>> ListProfilesAsResult(ListProfilesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListProfilesError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListProfilesRequest` | `src/AmazonIam/Requests/Operations/ListProfilesRequest.cs` |
| `ListProfilesResponse` | `src/AmazonIam/Models/ListProfilesResponse.cs` |
| `ListProfilesError` | `src/AmazonIam/Errors/ListProfilesError.cs` |
| `ValidationExceptionModel` | `src/AmazonIam/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonIam/Models/AccessDeniedException.cs` |
| `ServiceUnavailableException` | `src/AmazonIam/Models/ServiceUnavailableException.cs` |

### ListRoleTags

- **Auth**: `options.Sigv4`
- **Signature**: `ListRoleTags(ListRoleTagsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListRoleTagsError>> ListRoleTagsAsResult(ListRoleTagsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListRoleTagsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListRoleTagsOperationRequest` | `src/AmazonIam/Requests/Operations/ListRoleTagsOperationRequest.cs` |
| `ActionListRoleTagsRequest` | `src/AmazonIam/Models/ActionListRoleTagsRequest.cs` |
| `ListRoleTagsError` | `src/AmazonIam/Errors/ListRoleTagsError.cs` |

### ListSamlProviderTags

- **Auth**: `options.Sigv4`
- **Signature**: `ListSamlProviderTags(ListSamlProviderTagsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListSamlProviderTagsError>> ListSamlProviderTagsAsResult(ListSamlProviderTagsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListSamlProviderTagsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListSamlProviderTagsOperationRequest` | `src/AmazonIam/Requests/Operations/ListSamlProviderTagsOperationRequest.cs` |
| `ActionListSamlProviderTagsRequest` | `src/AmazonIam/Models/ActionListSamlProviderTagsRequest.cs` |
| `ListSamlProviderTagsError` | `src/AmazonIam/Errors/ListSamlProviderTagsError.cs` |

### ListServerCertificateTags

- **Auth**: `options.Sigv4`
- **Signature**: `ListServerCertificateTags(ListServerCertificateTagsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListServerCertificateTagsError>> ListServerCertificateTagsAsResult(ListServerCertificateTagsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListServerCertificateTagsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListServerCertificateTagsOperationRequest` | `src/AmazonIam/Requests/Operations/ListServerCertificateTagsOperationRequest.cs` |
| `ActionListServerCertificateTagsRequest` | `src/AmazonIam/Models/ActionListServerCertificateTagsRequest.cs` |
| `ListServerCertificateTagsError` | `src/AmazonIam/Errors/ListServerCertificateTagsError.cs` |

### ListSubjects

- **Server group**: `DefaultAwsIdentityAndAccessManagementCrlApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListSubjects(ListSubjectsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `pageSize` ← `PageSize`
- **Returns**: `ListSubjectsResponse`
- **Result**: `Task<ApiResult<ListSubjectsResponse, ListSubjectsError>> ListSubjectsAsResult(ListSubjectsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListSubjectsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListSubjectsRequest` | `src/AmazonIam/Requests/Operations/ListSubjectsRequest.cs` |
| `ListSubjectsResponse` | `src/AmazonIam/Models/ListSubjectsResponse.cs` |
| `ListSubjectsError` | `src/AmazonIam/Errors/ListSubjectsError.cs` |
| `ValidationExceptionModel` | `src/AmazonIam/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonIam/Models/AccessDeniedException.cs` |
| `ServiceUnavailableException` | `src/AmazonIam/Models/ServiceUnavailableException.cs` |

### ListTagsForResource

- **Server group**: `DefaultAwsIdentityAndAccessManagementCrlApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListTagsForResource(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceArn`
- **Query params (wire ← C#)**: `resourceArn` ← `ResourceArn`
- **Returns**: `ListTagsForResourceResponse`
- **Result**: `Task<ApiResult<ListTagsForResourceResponse, ListTagsForResourceError>> ListTagsForResourceAsResult(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListTagsForResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTagsForResourceRequest` | `src/AmazonIam/Requests/Operations/ListTagsForResourceRequest.cs` |
| `ListTagsForResourceResponse` | `src/AmazonIam/Models/ListTagsForResourceResponse.cs` |
| `ListTagsForResourceError` | `src/AmazonIam/Errors/ListTagsForResourceError.cs` |
| `ValidationExceptionModel` | `src/AmazonIam/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonIam/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIam/Models/ResourceNotFoundException.cs` |
| `ServiceUnavailableException` | `src/AmazonIam/Models/ServiceUnavailableException.cs` |

### ListTrustAnchors

- **Server group**: `DefaultAwsIdentityAndAccessManagementCrlApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListTrustAnchors(ListTrustAnchorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `pageSize` ← `PageSize`
- **Returns**: `ListTrustAnchorsResponse`
- **Result**: `Task<ApiResult<ListTrustAnchorsResponse, ListTrustAnchorsError>> ListTrustAnchorsAsResult(ListTrustAnchorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListTrustAnchorsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTrustAnchorsRequest` | `src/AmazonIam/Requests/Operations/ListTrustAnchorsRequest.cs` |
| `ListTrustAnchorsResponse` | `src/AmazonIam/Models/ListTrustAnchorsResponse.cs` |
| `ListTrustAnchorsError` | `src/AmazonIam/Errors/ListTrustAnchorsError.cs` |
| `ValidationExceptionModel` | `src/AmazonIam/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonIam/Models/AccessDeniedException.cs` |
| `ServiceUnavailableException` | `src/AmazonIam/Models/ServiceUnavailableException.cs` |

### ListUserTags

- **Auth**: `options.Sigv4`
- **Signature**: `ListUserTags(ListUserTagsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListUserTagsError>> ListUserTagsAsResult(ListUserTagsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListUserTagsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListUserTagsOperationRequest` | `src/AmazonIam/Requests/Operations/ListUserTagsOperationRequest.cs` |
| `ActionListUserTagsRequest` | `src/AmazonIam/Models/ActionListUserTagsRequest.cs` |
| `ListUserTagsError` | `src/AmazonIam/Errors/ListUserTagsError.cs` |

### PutAccountProperties

- **Auth**: `options.Sigv4`
- **Signature**: `PutAccountProperties(PutAccountPropertiesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, PutAccountPropertiesError>> PutAccountPropertiesAsResult(PutAccountPropertiesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutAccountPropertiesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutAccountPropertiesOperationRequest` | `src/AmazonIam/Requests/Operations/PutAccountPropertiesOperationRequest.cs` |
| `ActionPutAccountPropertiesRequest` | `src/AmazonIam/Models/ActionPutAccountPropertiesRequest.cs` |
| `PutAccountPropertiesError` | `src/AmazonIam/Errors/PutAccountPropertiesError.cs` |

### PutAttributeMapping

- **Server group**: `DefaultAwsIdentityAndAccessManagementCrlApi`
- **Auth**: `options.Sigv4`
- **Signature**: `PutAttributeMapping(PutAttributeMappingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProfileId`
- **Returns**: `PutAttributeMappingResponse`
- **Result**: `Task<ApiResult<PutAttributeMappingResponse, PutAttributeMappingError>> PutAttributeMappingAsResult(PutAttributeMappingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutAttributeMappingError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutAttributeMappingRequest` | `src/AmazonIam/Requests/Operations/PutAttributeMappingRequest.cs` |
| `ProfilesMappingsRequest` | `src/AmazonIam/Models/ProfilesMappingsRequest.cs` |
| `PutAttributeMappingResponse` | `src/AmazonIam/Models/PutAttributeMappingResponse.cs` |
| `PutAttributeMappingError` | `src/AmazonIam/Errors/PutAttributeMappingError.cs` |
| `ValidationExceptionModel` | `src/AmazonIam/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonIam/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIam/Models/ResourceNotFoundException.cs` |
| `ServiceUnavailableException` | `src/AmazonIam/Models/ServiceUnavailableException.cs` |

### PutNotificationSettings

- **Server group**: `DefaultAwsIdentityAndAccessManagementCrlApi`
- **Auth**: `options.Sigv4`
- **Signature**: `PutNotificationSettings(PutNotificationSettingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `PutNotificationSettingsResponse`
- **Result**: `Task<ApiResult<PutNotificationSettingsResponse, PutNotificationSettingsError>> PutNotificationSettingsAsResult(PutNotificationSettingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutNotificationSettingsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutNotificationSettingsRequest` | `src/AmazonIam/Requests/Operations/PutNotificationSettingsRequest.cs` |
| `PutNotificationsSettingsRequest` | `src/AmazonIam/Models/PutNotificationsSettingsRequest.cs` |
| `PutNotificationSettingsResponse` | `src/AmazonIam/Models/PutNotificationSettingsResponse.cs` |
| `PutNotificationSettingsError` | `src/AmazonIam/Errors/PutNotificationSettingsError.cs` |
| `ValidationExceptionModel` | `src/AmazonIam/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonIam/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIam/Models/ResourceNotFoundException.cs` |
| `ServiceUnavailableException` | `src/AmazonIam/Models/ServiceUnavailableException.cs` |

### PutRolePermissionsBoundary

- **Auth**: `options.Sigv4`
- **Signature**: `PutRolePermissionsBoundary(PutRolePermissionsBoundaryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, PutRolePermissionsBoundaryError>> PutRolePermissionsBoundaryAsResult(PutRolePermissionsBoundaryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutRolePermissionsBoundaryError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutRolePermissionsBoundaryOperationRequest` | `src/AmazonIam/Requests/Operations/PutRolePermissionsBoundaryOperationRequest.cs` |
| `ActionPutRolePermissionsBoundaryRequest` | `src/AmazonIam/Models/ActionPutRolePermissionsBoundaryRequest.cs` |
| `PutRolePermissionsBoundaryError` | `src/AmazonIam/Errors/PutRolePermissionsBoundaryError.cs` |

### PutUserPermissionsBoundary

- **Auth**: `options.Sigv4`
- **Signature**: `PutUserPermissionsBoundary(PutUserPermissionsBoundaryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, PutUserPermissionsBoundaryError>> PutUserPermissionsBoundaryAsResult(PutUserPermissionsBoundaryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutUserPermissionsBoundaryError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutUserPermissionsBoundaryOperationRequest` | `src/AmazonIam/Requests/Operations/PutUserPermissionsBoundaryOperationRequest.cs` |
| `ActionPutUserPermissionsBoundaryRequest` | `src/AmazonIam/Models/ActionPutUserPermissionsBoundaryRequest.cs` |
| `PutUserPermissionsBoundaryError` | `src/AmazonIam/Errors/PutUserPermissionsBoundaryError.cs` |

### RemoveClientIdFromOpenIdConnectProvider

- **Auth**: `options.Sigv4`
- **Signature**: `RemoveClientIdFromOpenIdConnectProvider(RemoveClientIdFromOpenIdConnectProviderOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RemoveClientIdFromOpenIdConnectProviderError>> RemoveClientIdFromOpenIdConnectProviderAsResult(RemoveClientIdFromOpenIdConnectProviderOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RemoveClientIdFromOpenIdConnectProviderError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RemoveClientIdFromOpenIdConnectProviderOperationRequest` | `src/AmazonIam/Requests/Operations/RemoveClientIdFromOpenIdConnectProviderOperationRequest.cs` |
| `ActionRemoveClientIdFromOpenIdConnectProviderRequest` | `src/AmazonIam/Models/ActionRemoveClientIdFromOpenIdConnectProviderRequest.cs` |
| `RemoveClientIdFromOpenIdConnectProviderError` | `src/AmazonIam/Errors/RemoveClientIdFromOpenIdConnectProviderError.cs` |

### ResetNotificationSettings

- **Server group**: `DefaultAwsIdentityAndAccessManagementCrlApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ResetNotificationSettings(ResetNotificationSettingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ResetNotificationSettingsResponse`
- **Result**: `Task<ApiResult<ResetNotificationSettingsResponse, ResetNotificationSettingsError>> ResetNotificationSettingsAsResult(ResetNotificationSettingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ResetNotificationSettingsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ResetNotificationSettingsRequest` | `src/AmazonIam/Requests/Operations/ResetNotificationSettingsRequest.cs` |
| `ResetNotificationsSettingsRequest` | `src/AmazonIam/Models/ResetNotificationsSettingsRequest.cs` |
| `ResetNotificationSettingsResponse` | `src/AmazonIam/Models/ResetNotificationSettingsResponse.cs` |
| `ResetNotificationSettingsError` | `src/AmazonIam/Errors/ResetNotificationSettingsError.cs` |
| `ValidationExceptionModel` | `src/AmazonIam/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonIam/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIam/Models/ResourceNotFoundException.cs` |
| `ServiceUnavailableException` | `src/AmazonIam/Models/ServiceUnavailableException.cs` |

### ResyncMfaDevice

- **Auth**: `options.Sigv4`
- **Signature**: `ResyncMfaDevice(ResyncMfaDeviceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ResyncMfaDeviceError>> ResyncMfaDeviceAsResult(ResyncMfaDeviceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ResyncMfaDeviceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [403, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ResyncMfaDeviceOperationRequest` | `src/AmazonIam/Requests/Operations/ResyncMfaDeviceOperationRequest.cs` |
| `ActionResyncMfaDeviceRequest` | `src/AmazonIam/Models/ActionResyncMfaDeviceRequest.cs` |
| `ResyncMfaDeviceError` | `src/AmazonIam/Errors/ResyncMfaDeviceError.cs` |

### SendDelegationToken

- **Auth**: `options.Sigv4`
- **Signature**: `SendDelegationToken(SendDelegationTokenOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, SendDelegationTokenError>> SendDelegationTokenAsResult(SendDelegationTokenOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SendDelegationTokenError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SendDelegationTokenOperationRequest` | `src/AmazonIam/Requests/Operations/SendDelegationTokenOperationRequest.cs` |
| `ActionSendDelegationTokenRequest` | `src/AmazonIam/Models/ActionSendDelegationTokenRequest.cs` |
| `SendDelegationTokenError` | `src/AmazonIam/Errors/SendDelegationTokenError.cs` |

### SetDefaultPolicyVersion

- **Auth**: `options.Sigv4`
- **Signature**: `SetDefaultPolicyVersion(SetDefaultPolicyVersionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, SetDefaultPolicyVersionError>> SetDefaultPolicyVersionAsResult(SetDefaultPolicyVersionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SetDefaultPolicyVersionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SetDefaultPolicyVersionOperationRequest` | `src/AmazonIam/Requests/Operations/SetDefaultPolicyVersionOperationRequest.cs` |
| `ActionSetDefaultPolicyVersionRequest` | `src/AmazonIam/Models/ActionSetDefaultPolicyVersionRequest.cs` |
| `SetDefaultPolicyVersionError` | `src/AmazonIam/Errors/SetDefaultPolicyVersionError.cs` |

### SetSecurityTokenServicePreferences

- **Auth**: `options.Sigv4`
- **Signature**: `SetSecurityTokenServicePreferences(SetSecurityTokenServicePreferencesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, SetSecurityTokenServicePreferencesError>> SetSecurityTokenServicePreferencesAsResult(SetSecurityTokenServicePreferencesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SetSecurityTokenServicePreferencesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SetSecurityTokenServicePreferencesOperationRequest` | `src/AmazonIam/Requests/Operations/SetSecurityTokenServicePreferencesOperationRequest.cs` |
| `ActionSetSecurityTokenServicePreferencesRequest` | `src/AmazonIam/Models/ActionSetSecurityTokenServicePreferencesRequest.cs` |
| `SetSecurityTokenServicePreferencesError` | `src/AmazonIam/Errors/SetSecurityTokenServicePreferencesError.cs` |

### SimulateCustomPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `SimulateCustomPolicy(SimulateCustomPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, SimulateCustomPolicyError>> SimulateCustomPolicyAsResult(SimulateCustomPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SimulateCustomPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SimulateCustomPolicyOperationRequest` | `src/AmazonIam/Requests/Operations/SimulateCustomPolicyOperationRequest.cs` |
| `ActionSimulateCustomPolicyRequest` | `src/AmazonIam/Models/ActionSimulateCustomPolicyRequest.cs` |
| `SimulateCustomPolicyError` | `src/AmazonIam/Errors/SimulateCustomPolicyError.cs` |

### SimulatePrincipalPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `SimulatePrincipalPolicy(SimulatePrincipalPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, SimulatePrincipalPolicyError>> SimulatePrincipalPolicyAsResult(SimulatePrincipalPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SimulatePrincipalPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SimulatePrincipalPolicyOperationRequest` | `src/AmazonIam/Requests/Operations/SimulatePrincipalPolicyOperationRequest.cs` |
| `ActionSimulatePrincipalPolicyRequest` | `src/AmazonIam/Models/ActionSimulatePrincipalPolicyRequest.cs` |
| `SimulatePrincipalPolicyError` | `src/AmazonIam/Errors/SimulatePrincipalPolicyError.cs` |

### TagResource

- **Server group**: `DefaultAwsIdentityAndAccessManagementCrlApi`
- **Auth**: `options.Sigv4`
- **Signature**: `TagResource(TagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, TagResourceError>> TagResourceAsResult(TagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<TagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetTooManyTagsException([NotNullWhen(true)] out TooManyTagsException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TagResourceOperationRequest` | `src/AmazonIam/Requests/Operations/TagResourceOperationRequest.cs` |
| `TagResourceRequest` | `src/AmazonIam/Models/TagResourceRequest.cs` |
| `TagResourceError` | `src/AmazonIam/Errors/TagResourceError.cs` |
| `TooManyTagsException` | `src/AmazonIam/Models/TooManyTagsException.cs` |
| `AccessDeniedException` | `src/AmazonIam/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIam/Models/ResourceNotFoundException.cs` |
| `ServiceUnavailableException` | `src/AmazonIam/Models/ServiceUnavailableException.cs` |

### UntagResource

- **Server group**: `DefaultAwsIdentityAndAccessManagementCrlApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UntagResource(UntagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UntagResourceError>> UntagResourceAsResult(UntagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UntagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UntagResourceOperationRequest` | `src/AmazonIam/Requests/Operations/UntagResourceOperationRequest.cs` |
| `UntagResourceRequest` | `src/AmazonIam/Models/UntagResourceRequest.cs` |
| `UntagResourceError` | `src/AmazonIam/Errors/UntagResourceError.cs` |
| `ValidationExceptionModel` | `src/AmazonIam/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonIam/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIam/Models/ResourceNotFoundException.cs` |
| `ServiceUnavailableException` | `src/AmazonIam/Models/ServiceUnavailableException.cs` |

### UpdateAssumeRolePolicy

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateAssumeRolePolicy(UpdateAssumeRolePolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UpdateAssumeRolePolicyError>> UpdateAssumeRolePolicyAsResult(UpdateAssumeRolePolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateAssumeRolePolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateAssumeRolePolicyOperationRequest` | `src/AmazonIam/Requests/Operations/UpdateAssumeRolePolicyOperationRequest.cs` |
| `ActionUpdateAssumeRolePolicyRequest` | `src/AmazonIam/Models/ActionUpdateAssumeRolePolicyRequest.cs` |
| `UpdateAssumeRolePolicyError` | `src/AmazonIam/Errors/UpdateAssumeRolePolicyError.cs` |

### UpdateOpenIdConnectProviderThumbprint

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateOpenIdConnectProviderThumbprint(UpdateOpenIdConnectProviderThumbprintOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UpdateOpenIdConnectProviderThumbprintError>> UpdateOpenIdConnectProviderThumbprintAsResult(UpdateOpenIdConnectProviderThumbprintOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateOpenIdConnectProviderThumbprintError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateOpenIdConnectProviderThumbprintOperationRequest` | `src/AmazonIam/Requests/Operations/UpdateOpenIdConnectProviderThumbprintOperationRequest.cs` |
| `ActionUpdateOpenIdConnectProviderThumbprintRequest` | `src/AmazonIam/Models/ActionUpdateOpenIdConnectProviderThumbprintRequest.cs` |
| `UpdateOpenIdConnectProviderThumbprintError` | `src/AmazonIam/Errors/UpdateOpenIdConnectProviderThumbprintError.cs` |

### UpdateRoleDescription

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateRoleDescription(UpdateRoleDescriptionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UpdateRoleDescriptionError>> UpdateRoleDescriptionAsResult(UpdateRoleDescriptionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateRoleDescriptionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateRoleDescriptionOperationRequest` | `src/AmazonIam/Requests/Operations/UpdateRoleDescriptionOperationRequest.cs` |
| `ActionUpdateRoleDescriptionRequest` | `src/AmazonIam/Models/ActionUpdateRoleDescriptionRequest.cs` |
| `UpdateRoleDescriptionError` | `src/AmazonIam/Errors/UpdateRoleDescriptionError.cs` |

### UploadServerCertificate

- **Auth**: `options.Sigv4`
- **Signature**: `UploadServerCertificate(UploadServerCertificateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UploadServerCertificateError>> UploadServerCertificateAsResult(UploadServerCertificateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UploadServerCertificateError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UploadServerCertificateOperationRequest` | `src/AmazonIam/Requests/Operations/UploadServerCertificateOperationRequest.cs` |
| `ActionUploadServerCertificateRequest` | `src/AmazonIam/Models/ActionUploadServerCertificateRequest.cs` |
| `UploadServerCertificateError` | `src/AmazonIam/Errors/UploadServerCertificateError.cs` |

### UploadSigningCertificate

- **Auth**: `options.Sigv4`
- **Signature**: `UploadSigningCertificate(UploadSigningCertificateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UploadSigningCertificateError>> UploadSigningCertificateAsResult(UploadSigningCertificateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UploadSigningCertificateError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UploadSigningCertificateOperationRequest` | `src/AmazonIam/Requests/Operations/UploadSigningCertificateOperationRequest.cs` |
| `ActionUploadSigningCertificateRequest` | `src/AmazonIam/Models/ActionUploadSigningCertificateRequest.cs` |
| `UploadSigningCertificateError` | `src/AmazonIam/Errors/UploadSigningCertificateError.cs` |

### UploadSshPublicKey

- **Auth**: `options.Sigv4`
- **Signature**: `UploadSshPublicKey(UploadSshPublicKeyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UploadSshPublicKeyError>> UploadSshPublicKeyAsResult(UploadSshPublicKeyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UploadSshPublicKeyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UploadSshPublicKeyOperationRequest` | `src/AmazonIam/Requests/Operations/UploadSshPublicKeyOperationRequest.cs` |
| `ActionUploadSshPublicKeyRequest` | `src/AmazonIam/Models/ActionUploadSshPublicKeyRequest.cs` |
| `UploadSshPublicKeyError` | `src/AmazonIam/Errors/UploadSshPublicKeyError.cs` |

