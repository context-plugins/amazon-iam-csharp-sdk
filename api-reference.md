# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and every operation's `…AsResult` sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [AmazonIamClient](src/AmazonIam/AmazonIamClient.cs)

## AccessKeys

> Source: [AccessKeys](src/AmazonIam/Api/AccessKeys.cs)

<details>
<summary><code>Task CreateAccessKey(CreateAccessKeyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new Amazon Web Services secret access key and corresponding Amazon Web Services access key ID for the specified user. The default status for new keys is Active. If you do not specify a user name, IAM determines the user name implicitly based on the Amazon Web Services access key ID signing the request. This operation works for access keys under the Amazon Web Services account. Consequently, you can use this operation to manage Amazon Web Services account root user credentials. This is true even if the Amazon Web Services account has no associated users. For information about quotas on the number of keys you can create, see IAM and STS quotas in the IAM User Guide. To ensure the security of your Amazon Web Services account, the secret access key is accessible only during key and user creation. You must save the key (for example, in a text file) if you want to be able to access it again. If a secret key is lost, you can delete the access keys for the associated user and then create new keys.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AccessKeys.CreateAccessKey(new CreateAccessKeyOperationRequest
    {
        Body = new ActionCreateAccessKeyRequest(),
    });
}
catch (ApiException<CreateAccessKeyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AccessKeys.CreateAccessKeyAsResult(new CreateAccessKeyOperationRequest
{
    Body = new ActionCreateAccessKeyRequest(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateAccessKeyOperationRequest](src/AmazonIam/Requests/AccessKeys/CreateAccessKeyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[CreateAccessKeyError](src/AmazonIam/Errors/CreateAccessKeyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateAccessKeyError&gt;&gt; CreateAccessKeyAsResult(CreateAccessKeyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteAccessKey(DeleteAccessKeyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the access key pair associated with the specified IAM user. If you do not specify a user name, IAM determines the user name implicitly based on the Amazon Web Services access key ID signing the request. This operation works for access keys under the Amazon Web Services account. Consequently, you can use this operation to manage Amazon Web Services account root user credentials even if the Amazon Web Services account has no associated users.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AccessKeys.DeleteAccessKey(new DeleteAccessKeyOperationRequest
    {
        Body = new ActionDeleteAccessKeyRequest { AccessKeyId = "some example string" },
    });
}
catch (ApiException<DeleteAccessKeyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AccessKeys.DeleteAccessKeyAsResult(new DeleteAccessKeyOperationRequest
{
    Body = new ActionDeleteAccessKeyRequest { AccessKeyId = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAccessKeyOperationRequest](src/AmazonIam/Requests/AccessKeys/DeleteAccessKeyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[DeleteAccessKeyError](src/AmazonIam/Errors/DeleteAccessKeyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteAccessKeyError&gt;&gt; DeleteAccessKeyAsResult(DeleteAccessKeyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListAccessKeys(ListAccessKeysOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about the access key IDs associated with the specified IAM user. If there is none, the operation returns an empty list. Although each user is limited to a small number of keys, you can still paginate the results using the MaxItems and Marker parameters. If the UserName is not specified, the user name is determined implicitly based on the Amazon Web Services access key ID used to sign the request. If a temporary access key is used, then UserName is required. If a long-term key is assigned to the user, then UserName is not required. This operation works for access keys under the Amazon Web Services account. If the Amazon Web Services account has no associated users, the root user returns it's own access key IDs by running this command. To ensure the security of your Amazon Web Services account, the secret access key is accessible only during key and user creation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AccessKeys.ListAccessKeys(new ListAccessKeysOperationRequest
    {
        Body = new ActionListAccessKeysRequest(),
    });
}
catch (ApiException<ListAccessKeysError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AccessKeys.ListAccessKeysAsResult(new ListAccessKeysOperationRequest
{
    Body = new ActionListAccessKeysRequest(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAccessKeysOperationRequest](src/AmazonIam/Requests/AccessKeys/ListAccessKeysOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[ListAccessKeysError](src/AmazonIam/Errors/ListAccessKeysError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListAccessKeysError&gt;&gt; ListAccessKeysAsResult(ListAccessKeysOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateAccessKey(UpdateAccessKeyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Changes the status of the specified access key from Active to Inactive, or vice versa. This operation can be used to disable a user's key as part of a key rotation workflow. If the UserName is not specified, the user name is determined implicitly based on the Amazon Web Services access key ID used to sign the request. If a temporary access key is used, then UserName is required. If a long-term key is assigned to the user, then UserName is not required. This operation works for access keys under the Amazon Web Services account. Consequently, you can use this operation to manage Amazon Web Services account root user credentials even if the Amazon Web Services account has no associated users. For information about rotating keys, see Managing keys and certificates in the IAM User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AccessKeys.UpdateAccessKey(new UpdateAccessKeyOperationRequest
    {
        Body = new ActionUpdateAccessKeyRequest
        {
            AccessKeyId = "some example string",
            Status = StatusVariantAkjshq.Active,
        },
    });
}
catch (ApiException<UpdateAccessKeyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AccessKeys.UpdateAccessKeyAsResult(new UpdateAccessKeyOperationRequest
{
    Body = new ActionUpdateAccessKeyRequest
    {
        AccessKeyId = "some example string",
        Status = StatusVariantAkjshq.Active,
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateAccessKeyOperationRequest](src/AmazonIam/Requests/AccessKeys/UpdateAccessKeyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[UpdateAccessKeyError](src/AmazonIam/Errors/UpdateAccessKeyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UpdateAccessKeyError&gt;&gt; UpdateAccessKeyAsResult(UpdateAccessKeyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## AccountPasswordPolicy

> Source: [AccountPasswordPolicy](src/AmazonIam/Api/AccountPasswordPolicy.cs)

<details>
<summary><code>Task DeleteAccountPasswordPolicy(DeleteAccountPasswordPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the password policy for the Amazon Web Services account. There are no parameters.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AccountPasswordPolicy.DeleteAccountPasswordPolicy(new DeleteAccountPasswordPolicyRequest
    {
        Body = new ActionDeleteAccountPasswordPolicyRequest(),
    });
}
catch (ApiException<DeleteAccountPasswordPolicyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AccountPasswordPolicy.DeleteAccountPasswordPolicyAsResult(
    new DeleteAccountPasswordPolicyRequest { Body = new ActionDeleteAccountPasswordPolicyRequest() });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAccountPasswordPolicyRequest](src/AmazonIam/Requests/AccountPasswordPolicy/DeleteAccountPasswordPolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[DeleteAccountPasswordPolicyError](src/AmazonIam/Errors/DeleteAccountPasswordPolicyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteAccountPasswordPolicyError&gt;&gt; DeleteAccountPasswordPolicyAsResult(DeleteAccountPasswordPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetAccountPasswordPolicy(GetAccountPasswordPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the password policy for the Amazon Web Services account. This tells you the complexity requirements and mandatory rotation periods for the IAM user passwords in your account. For more information about using a password policy, see Managing an IAM password policy.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AccountPasswordPolicy.GetAccountPasswordPolicy(new GetAccountPasswordPolicyRequest
    {
        Body = new ActionGetAccountPasswordPolicyRequest(),
    });
}
catch (ApiException<GetAccountPasswordPolicyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AccountPasswordPolicy.GetAccountPasswordPolicyAsResult(new GetAccountPasswordPolicyRequest
{
    Body = new ActionGetAccountPasswordPolicyRequest(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAccountPasswordPolicyRequest](src/AmazonIam/Requests/AccountPasswordPolicy/GetAccountPasswordPolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[GetAccountPasswordPolicyError](src/AmazonIam/Errors/GetAccountPasswordPolicyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetAccountPasswordPolicyError&gt;&gt; GetAccountPasswordPolicyAsResult(GetAccountPasswordPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateAccountPasswordPolicy(UpdateAccountPasswordPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the password policy settings for the Amazon Web Services account. This operation does not support partial updates. No parameters are required, but if you do not specify a parameter, that parameter's value reverts to its default value. See the Request Parameters section for each parameter's default value. Also note that some parameters do not allow the default parameter to be explicitly set. Instead, to invoke the default value, do not include that parameter when you invoke the operation. For more information about using a password policy, see Managing an IAM password policy in the IAM User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AccountPasswordPolicy.UpdateAccountPasswordPolicy(new UpdateAccountPasswordPolicyOperationRequest
    {
        Body = new ActionUpdateAccountPasswordPolicyRequest(),
    });
}
catch (ApiException<UpdateAccountPasswordPolicyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AccountPasswordPolicy.UpdateAccountPasswordPolicyAsResult(
    new UpdateAccountPasswordPolicyOperationRequest { Body = new ActionUpdateAccountPasswordPolicyRequest() });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateAccountPasswordPolicyOperationRequest](src/AmazonIam/Requests/AccountPasswordPolicy/UpdateAccountPasswordPolicyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[UpdateAccountPasswordPolicyError](src/AmazonIam/Errors/UpdateAccountPasswordPolicyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UpdateAccountPasswordPolicyError&gt;&gt; UpdateAccountPasswordPolicyAsResult(UpdateAccountPasswordPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Crl

> Source: [Crl](src/AmazonIam/Api/Crl.cs)

<details>
<summary><code>Task&lt;CrlDetailResponse&gt; DeleteCrl(DeleteCrlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a certificate revocation list (CRL). Required permissions: rolesanywhere:DeleteCrl.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Crl.DeleteCrl(new DeleteCrlRequest { CrlId = "some example string" });
    // TODO: Handle 'response' of type CrlDetailResponse
}
catch (ApiException<DeleteCrlError> ex)
{
    if (ex.Error.TryGetAccessDeniedException(out var error))
    {
        // TODO: Handle 'error' of type AccessDeniedException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Crl.DeleteCrlAsResult(new DeleteCrlRequest { CrlId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CrlDetailResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetAccessDeniedException(out var payload))
    {
        // TODO: Handle 'payload' of type AccessDeniedException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteCrlRequest](src/AmazonIam/Requests/Crl/DeleteCrlRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CrlDetailResponse](src/AmazonIam/Models/CrlDetailResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[DeleteCrlError](src/AmazonIam/Errors/DeleteCrlError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CrlDetailResponse, DeleteCrlError&gt;&gt; DeleteCrlAsResult(DeleteCrlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CrlDetailResponse&gt; GetCrl(GetCrlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets a certificate revocation list (CRL). Required permissions: rolesanywhere:GetCrl.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Crl.GetCrl(new GetCrlRequest { CrlId = "some example string" });
    // TODO: Handle 'response' of type CrlDetailResponse
}
catch (ApiException<GetCrlError> ex)
{
    if (ex.Error.TryGetResourceNotFoundException(out var error))
    {
        // TODO: Handle 'error' of type ResourceNotFoundException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Crl.GetCrlAsResult(new GetCrlRequest { CrlId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CrlDetailResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetResourceNotFoundException(out var payload))
    {
        // TODO: Handle 'payload' of type ResourceNotFoundException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCrlRequest](src/AmazonIam/Requests/Crl/GetCrlRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CrlDetailResponse](src/AmazonIam/Models/CrlDetailResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[GetCrlError](src/AmazonIam/Errors/GetCrlError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CrlDetailResponse, GetCrlError&gt;&gt; GetCrlAsResult(GetCrlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CrlDetailResponse&gt; ImportCrl(ImportCrlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Imports the certificate revocation list (CRL). A CRL is a list of certificates that have been revoked by the issuing certificate Authority (CA).In order to be properly imported, a CRL must be in PEM format. IAM Roles Anywhere validates against the CRL before issuing credentials. Required permissions: rolesanywhere:ImportCrl.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Crl.ImportCrl(new ImportCrlRequest());
    // TODO: Handle 'response' of type CrlDetailResponse
}
catch (ApiException<ImportCrlError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Crl.ImportCrlAsResult(new ImportCrlRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CrlDetailResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ImportCrlRequest](src/AmazonIam/Requests/Crl/ImportCrlRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CrlDetailResponse](src/AmazonIam/Models/CrlDetailResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[ImportCrlError](src/AmazonIam/Errors/ImportCrlError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CrlDetailResponse, ImportCrlError&gt;&gt; ImportCrlAsResult(ImportCrlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListCrlsResponse&gt; ListCrls(ListCrlsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all certificate revocation lists (CRL) in the authenticated account and Amazon Web Services Region. Required permissions: rolesanywhere:ListCrls.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Crl.ListCrls(new ListCrlsRequest());
    // TODO: Handle 'response' of type ListCrlsResponse
}
catch (ApiException<ListCrlsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Crl.ListCrlsAsResult(new ListCrlsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListCrlsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListCrlsRequest](src/AmazonIam/Requests/Crl/ListCrlsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListCrlsResponse](src/AmazonIam/Models/ListCrlsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[ListCrlsError](src/AmazonIam/Errors/ListCrlsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListCrlsResponse, ListCrlsError&gt;&gt; ListCrlsAsResult(ListCrlsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CrlDetailResponse&gt; UpdateCrl(UpdateCrlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the certificate revocation list (CRL). A CRL is a list of certificates that have been revoked by the issuing certificate authority (CA). IAM Roles Anywhere validates against the CRL before issuing credentials. Required permissions: rolesanywhere:UpdateCrl.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Crl.UpdateCrl(new UpdateCrlRequest { CrlId = "some example string" });
    // TODO: Handle 'response' of type CrlDetailResponse
}
catch (ApiException<UpdateCrlError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Crl.UpdateCrlAsResult(new UpdateCrlRequest { CrlId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CrlDetailResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateCrlRequest](src/AmazonIam/Requests/Crl/UpdateCrlRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CrlDetailResponse](src/AmazonIam/Models/CrlDetailResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[UpdateCrlError](src/AmazonIam/Errors/UpdateCrlError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CrlDetailResponse, UpdateCrlError&gt;&gt; UpdateCrlAsResult(UpdateCrlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## DelegationRequestApi

> Source: [DelegationRequestApi](src/AmazonIam/Api/DelegationRequestApi.cs)

<details>
<summary><code>Task AcceptDelegationRequest(AcceptDelegationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Accepts a delegation request, granting the requested temporary access. Once the delegation request is accepted, it is eligible to send the exchange token to the partner. The SendDelegationToken API has to be explicitly called to send the delegation token. At the time of acceptance, IAM records the details and the state of the identity that called this API. This is the identity that gets mapped to the delegated credential. An accepted request may be rejected before the exchange token is sent to the partner.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DelegationRequestApi.AcceptDelegationRequest(new AcceptDelegationRequest
    {
        Body = new ActionAcceptDelegationRequestRequest { DelegationRequestId = "some example string" },
    });
}
catch (ApiException<AcceptDelegationRequestError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DelegationRequestApi.AcceptDelegationRequestAsResult(new AcceptDelegationRequest
{
    Body = new ActionAcceptDelegationRequestRequest { DelegationRequestId = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AcceptDelegationRequest](src/AmazonIam/Requests/DelegationRequestApi/AcceptDelegationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[AcceptDelegationRequestError](src/AmazonIam/Errors/AcceptDelegationRequestError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, AcceptDelegationRequestError&gt;&gt; AcceptDelegationRequestAsResult(AcceptDelegationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task AssociateDelegationRequest(AssociateDelegationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Associates a delegation request with the current identity. If the partner that created the delegation request has specified the owner account during creation, only an identity from that owner account can call the AssociateDelegationRequest API for the specified delegation request. Once the AssociateDelegationRequest API call is successful, the ARN of the current calling identity will be stored as the ownerId of the request. If the partner that created the delegation request has not specified the owner account during creation, any caller from any account can call the AssociateDelegationRequest API for the delegation request. Once this API call is successful, the ARN of the current calling identity will be stored as the ownerId and the Amazon Web Services account ID of the current calling identity will be stored as the ownerAccount of the request. For more details, see Managing Permissions for Delegation Requests.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DelegationRequestApi.AssociateDelegationRequest(new AssociateDelegationRequest
    {
        Body = new ActionAssociateDelegationRequestRequest { DelegationRequestId = "some example string" },
    });
}
catch (ApiException<AssociateDelegationRequestError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DelegationRequestApi.AssociateDelegationRequestAsResult(new AssociateDelegationRequest
{
    Body = new ActionAssociateDelegationRequestRequest { DelegationRequestId = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AssociateDelegationRequest](src/AmazonIam/Requests/DelegationRequestApi/AssociateDelegationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[AssociateDelegationRequestError](src/AmazonIam/Errors/AssociateDelegationRequestError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, AssociateDelegationRequestError&gt;&gt; AssociateDelegationRequestAsResult(AssociateDelegationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateDelegationRequest(CreateDelegationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an IAM delegation request for temporary access delegation. This API is not available for general use. In order to use this API, a caller first need to go through an onboarding process described in the partner onboarding documentation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DelegationRequestApi.CreateDelegationRequest(new CreateDelegationRequest
    {
        Body = new ActionCreateDelegationRequestRequest
        {
            Description = "some example string",
            Permissions = new DelegationPermission(),
            RequestorWorkflowId = "some example string",
            NotificationChannel = "some example string",
            SessionDuration = 1,
        },
    });
}
catch (ApiException<CreateDelegationRequestError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DelegationRequestApi.CreateDelegationRequestAsResult(new CreateDelegationRequest
{
    Body = new ActionCreateDelegationRequestRequest
    {
        Description = "some example string",
        Permissions = new DelegationPermission(),
        RequestorWorkflowId = "some example string",
        NotificationChannel = "some example string",
        SessionDuration = 1,
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateDelegationRequest](src/AmazonIam/Requests/DelegationRequestApi/CreateDelegationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[CreateDelegationRequestError](src/AmazonIam/Errors/CreateDelegationRequestError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateDelegationRequestError&gt;&gt; CreateDelegationRequestAsResult(CreateDelegationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetDelegationRequest(GetDelegationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about a specific delegation request. If a delegation request has no owner or owner account, GetDelegationRequest for that delegation request can be called by any account. If the owner account is assigned but there is no owner id, only identities within that owner account can call GetDelegationRequest for the delegation request. Once the delegation request is fully owned, the owner of the request gets a default permission to get that delegation request. For more details, see Managing Permissions for Delegation Requests.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DelegationRequestApi.GetDelegationRequest(new GetDelegationRequest
    {
        Body = new ActionGetDelegationRequestRequest { DelegationRequestId = "some example string" },
    });
}
catch (ApiException<GetDelegationRequestError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DelegationRequestApi.GetDelegationRequestAsResult(new GetDelegationRequest
{
    Body = new ActionGetDelegationRequestRequest { DelegationRequestId = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetDelegationRequest](src/AmazonIam/Requests/DelegationRequestApi/GetDelegationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[GetDelegationRequestError](src/AmazonIam/Errors/GetDelegationRequestError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetDelegationRequestError&gt;&gt; GetDelegationRequestAsResult(GetDelegationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListDelegationRequests(ListDelegationRequestsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists delegation requests based on the specified criteria. If a delegation request has no owner, even if it is assigned to a specific account, it will not be part of the ListDelegationRequests output for that account. For more details, see Managing Permissions for Delegation Requests.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DelegationRequestApi.ListDelegationRequests(new ListDelegationRequestsOperationRequest
    {
        Body = new ActionListDelegationRequestsRequest(),
    });
}
catch (ApiException<ListDelegationRequestsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DelegationRequestApi.ListDelegationRequestsAsResult(new ListDelegationRequestsOperationRequest
{
    Body = new ActionListDelegationRequestsRequest(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListDelegationRequestsOperationRequest](src/AmazonIam/Requests/DelegationRequestApi/ListDelegationRequestsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[ListDelegationRequestsError](src/AmazonIam/Errors/ListDelegationRequestsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListDelegationRequestsError&gt;&gt; ListDelegationRequestsAsResult(ListDelegationRequestsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RejectDelegationRequest(RejectDelegationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Rejects a delegation request, denying the requested temporary access. Once a request is rejected, it cannot be accepted or updated later. Rejected requests expire after 7 days. When rejecting a request, an optional explanation can be added using the Notes request parameter. For more details, see Managing Permissions for Delegation Requests.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DelegationRequestApi.RejectDelegationRequest(new RejectDelegationRequest
    {
        Body = new ActionRejectDelegationRequestRequest { DelegationRequestId = "some example string" },
    });
}
catch (ApiException<RejectDelegationRequestError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DelegationRequestApi.RejectDelegationRequestAsResult(new RejectDelegationRequest
{
    Body = new ActionRejectDelegationRequestRequest { DelegationRequestId = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RejectDelegationRequest](src/AmazonIam/Requests/DelegationRequestApi/RejectDelegationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[RejectDelegationRequestError](src/AmazonIam/Errors/RejectDelegationRequestError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, RejectDelegationRequestError&gt;&gt; RejectDelegationRequestAsResult(RejectDelegationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateDelegationRequest(UpdateDelegationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an existing delegation request with additional information. When the delegation request is updated, it reaches the PENDING_APPROVAL state. Once a delegation request has an owner, that owner gets a default permission to update the delegation request. For more details, see Managing Permissions for Delegation Requests.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DelegationRequestApi.UpdateDelegationRequest(new UpdateDelegationRequest
    {
        Body = new ActionUpdateDelegationRequestRequest { DelegationRequestId = "some example string" },
    });
}
catch (ApiException<UpdateDelegationRequestError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DelegationRequestApi.UpdateDelegationRequestAsResult(new UpdateDelegationRequest
{
    Body = new ActionUpdateDelegationRequestRequest { DelegationRequestId = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateDelegationRequest](src/AmazonIam/Requests/DelegationRequestApi/UpdateDelegationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[UpdateDelegationRequestError](src/AmazonIam/Errors/UpdateDelegationRequestError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UpdateDelegationRequestError&gt;&gt; UpdateDelegationRequestAsResult(UpdateDelegationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Disable

> Source: [Disable](src/AmazonIam/Api/Disable.cs)

<details>
<summary><code>Task&lt;CrlDetailResponse&gt; DisableCrl(DisableCrlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disables a certificate revocation list (CRL). Required permissions: rolesanywhere:DisableCrl.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Disable.DisableCrl(new DisableCrlRequest { CrlId = "some example string" });
    // TODO: Handle 'response' of type CrlDetailResponse
}
catch (ApiException<DisableCrlError> ex)
{
    if (ex.Error.TryGetAccessDeniedException(out var error))
    {
        // TODO: Handle 'error' of type AccessDeniedException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Disable.DisableCrlAsResult(new DisableCrlRequest { CrlId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CrlDetailResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetAccessDeniedException(out var payload))
    {
        // TODO: Handle 'payload' of type AccessDeniedException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DisableCrlRequest](src/AmazonIam/Requests/Disable/DisableCrlRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CrlDetailResponse](src/AmazonIam/Models/CrlDetailResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[DisableCrlError](src/AmazonIam/Errors/DisableCrlError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CrlDetailResponse, DisableCrlError&gt;&gt; DisableCrlAsResult(DisableCrlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ProfileDetailResponse&gt; DisableProfile(DisableProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disables a profile. When disabled, temporary credential requests with this profile fail. Required permissions: rolesanywhere:DisableProfile.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Disable.DisableProfile(new DisableProfileRequest { ProfileId = "some example string" });
    // TODO: Handle 'response' of type ProfileDetailResponse
}
catch (ApiException<DisableProfileError> ex)
{
    if (ex.Error.TryGetAccessDeniedException(out var error))
    {
        // TODO: Handle 'error' of type AccessDeniedException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Disable.DisableProfileAsResult(new DisableProfileRequest
{
    ProfileId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ProfileDetailResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetAccessDeniedException(out var payload))
    {
        // TODO: Handle 'payload' of type AccessDeniedException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DisableProfileRequest](src/AmazonIam/Requests/Disable/DisableProfileRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ProfileDetailResponse](src/AmazonIam/Models/ProfileDetailResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[DisableProfileError](src/AmazonIam/Errors/DisableProfileError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ProfileDetailResponse, DisableProfileError&gt;&gt; DisableProfileAsResult(DisableProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;TrustAnchorDetailResponse&gt; DisableTrustAnchor(DisableTrustAnchorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disables a trust anchor. When disabled, temporary credential requests specifying this trust anchor are unauthorized. Required permissions: rolesanywhere:DisableTrustAnchor.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Disable.DisableTrustAnchor(new DisableTrustAnchorRequest
    {
        TrustAnchorId = "some example string",
    });
    // TODO: Handle 'response' of type TrustAnchorDetailResponse
}
catch (ApiException<DisableTrustAnchorError> ex)
{
    if (ex.Error.TryGetAccessDeniedException(out var error))
    {
        // TODO: Handle 'error' of type AccessDeniedException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Disable.DisableTrustAnchorAsResult(new DisableTrustAnchorRequest
{
    TrustAnchorId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type TrustAnchorDetailResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetAccessDeniedException(out var payload))
    {
        // TODO: Handle 'payload' of type AccessDeniedException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DisableTrustAnchorRequest](src/AmazonIam/Requests/Disable/DisableTrustAnchorRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[TrustAnchorDetailResponse](src/AmazonIam/Models/TrustAnchorDetailResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[DisableTrustAnchorError](src/AmazonIam/Errors/DisableTrustAnchorError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;TrustAnchorDetailResponse, DisableTrustAnchorError&gt;&gt; DisableTrustAnchorAsResult(DisableTrustAnchorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Enable

> Source: [Enable](src/AmazonIam/Api/Enable.cs)

<details>
<summary><code>Task&lt;CrlDetailResponse&gt; EnableCrl(EnableCrlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Enables a certificate revocation list (CRL). When enabled, certificates stored in the CRL are unauthorized to receive session credentials. Required permissions: rolesanywhere:EnableCrl.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Enable.EnableCrl(new EnableCrlRequest { CrlId = "some example string" });
    // TODO: Handle 'response' of type CrlDetailResponse
}
catch (ApiException<EnableCrlError> ex)
{
    if (ex.Error.TryGetAccessDeniedException(out var error))
    {
        // TODO: Handle 'error' of type AccessDeniedException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Enable.EnableCrlAsResult(new EnableCrlRequest { CrlId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CrlDetailResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetAccessDeniedException(out var payload))
    {
        // TODO: Handle 'payload' of type AccessDeniedException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[EnableCrlRequest](src/AmazonIam/Requests/Enable/EnableCrlRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CrlDetailResponse](src/AmazonIam/Models/CrlDetailResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[EnableCrlError](src/AmazonIam/Errors/EnableCrlError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CrlDetailResponse, EnableCrlError&gt;&gt; EnableCrlAsResult(EnableCrlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ProfileDetailResponse&gt; EnableProfile(EnableProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Enables temporary credential requests for a profile. Required permissions: rolesanywhere:EnableProfile.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Enable.EnableProfile(new EnableProfileRequest { ProfileId = "some example string" });
    // TODO: Handle 'response' of type ProfileDetailResponse
}
catch (ApiException<EnableProfileError> ex)
{
    if (ex.Error.TryGetAccessDeniedException(out var error))
    {
        // TODO: Handle 'error' of type AccessDeniedException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Enable.EnableProfileAsResult(new EnableProfileRequest { ProfileId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ProfileDetailResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetAccessDeniedException(out var payload))
    {
        // TODO: Handle 'payload' of type AccessDeniedException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[EnableProfileRequest](src/AmazonIam/Requests/Enable/EnableProfileRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ProfileDetailResponse](src/AmazonIam/Models/ProfileDetailResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[EnableProfileError](src/AmazonIam/Errors/EnableProfileError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ProfileDetailResponse, EnableProfileError&gt;&gt; EnableProfileAsResult(EnableProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;TrustAnchorDetailResponse&gt; EnableTrustAnchor(EnableTrustAnchorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Enables a trust anchor. When enabled, certificates in the trust anchor chain are authorized for trust validation. Required permissions: rolesanywhere:EnableTrustAnchor.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Enable.EnableTrustAnchor(new EnableTrustAnchorRequest
    {
        TrustAnchorId = "some example string",
    });
    // TODO: Handle 'response' of type TrustAnchorDetailResponse
}
catch (ApiException<EnableTrustAnchorError> ex)
{
    if (ex.Error.TryGetAccessDeniedException(out var error))
    {
        // TODO: Handle 'error' of type AccessDeniedException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Enable.EnableTrustAnchorAsResult(new EnableTrustAnchorRequest
{
    TrustAnchorId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type TrustAnchorDetailResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetAccessDeniedException(out var payload))
    {
        // TODO: Handle 'payload' of type AccessDeniedException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[EnableTrustAnchorRequest](src/AmazonIam/Requests/Enable/EnableTrustAnchorRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[TrustAnchorDetailResponse](src/AmazonIam/Models/TrustAnchorDetailResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[EnableTrustAnchorError](src/AmazonIam/Errors/EnableTrustAnchorError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;TrustAnchorDetailResponse, EnableTrustAnchorError&gt;&gt; EnableTrustAnchorAsResult(EnableTrustAnchorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## GroupPolicy

> Source: [GroupPolicy](src/AmazonIam/Api/GroupPolicy.cs)

<details>
<summary><code>Task AttachGroupPolicy(AttachGroupPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Attaches the specified managed policy to the specified IAM group. You use this operation to attach a managed policy to a group. To embed an inline policy in a group, use PutGroupPolicy . As a best practice, you can validate your IAM policies. To learn more, see Validating IAM policies in the IAM User Guide. For more information about policies, see Managed policies and inline policies in the IAM User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.GroupPolicy.AttachGroupPolicy(new AttachGroupPolicyOperationRequest
    {
        Body = new ActionAttachGroupPolicyRequest
        {
            GroupName = "some example string",
            PolicyArn = "some example string",
        },
    });
}
catch (ApiException<AttachGroupPolicyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.GroupPolicy.AttachGroupPolicyAsResult(new AttachGroupPolicyOperationRequest
{
    Body = new ActionAttachGroupPolicyRequest { GroupName = "some example string", PolicyArn = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AttachGroupPolicyOperationRequest](src/AmazonIam/Requests/GroupPolicy/AttachGroupPolicyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[AttachGroupPolicyError](src/AmazonIam/Errors/AttachGroupPolicyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, AttachGroupPolicyError&gt;&gt; AttachGroupPolicyAsResult(AttachGroupPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteGroupPolicy(DeleteGroupPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified inline policy that is embedded in the specified IAM group. A group can also have managed policies attached to it. To detach a managed policy from a group, use DetachGroupPolicy. For more information about policies, refer to Managed policies and inline policies in the IAM User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.GroupPolicy.DeleteGroupPolicy(new DeleteGroupPolicyOperationRequest
    {
        Body = new ActionDeleteGroupPolicyRequest
        {
            GroupName = "some example string",
            PolicyName = "some example string",
        },
    });
}
catch (ApiException<DeleteGroupPolicyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.GroupPolicy.DeleteGroupPolicyAsResult(new DeleteGroupPolicyOperationRequest
{
    Body = new ActionDeleteGroupPolicyRequest { GroupName = "some example string", PolicyName = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteGroupPolicyOperationRequest](src/AmazonIam/Requests/GroupPolicy/DeleteGroupPolicyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[DeleteGroupPolicyError](src/AmazonIam/Errors/DeleteGroupPolicyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteGroupPolicyError&gt;&gt; DeleteGroupPolicyAsResult(DeleteGroupPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DetachGroupPolicy(DetachGroupPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes the specified managed policy from the specified IAM group. A group can also have inline policies embedded with it. To delete an inline policy, use DeleteGroupPolicy. For information about policies, see Managed policies and inline policies in the IAM User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.GroupPolicy.DetachGroupPolicy(new DetachGroupPolicyOperationRequest
    {
        Body = new ActionDetachGroupPolicyRequest
        {
            GroupName = "some example string",
            PolicyArn = "some example string",
        },
    });
}
catch (ApiException<DetachGroupPolicyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.GroupPolicy.DetachGroupPolicyAsResult(new DetachGroupPolicyOperationRequest
{
    Body = new ActionDetachGroupPolicyRequest { GroupName = "some example string", PolicyArn = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DetachGroupPolicyOperationRequest](src/AmazonIam/Requests/GroupPolicy/DetachGroupPolicyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[DetachGroupPolicyError](src/AmazonIam/Errors/DetachGroupPolicyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DetachGroupPolicyError&gt;&gt; DetachGroupPolicyAsResult(DetachGroupPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetGroupPolicy(GetGroupPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the specified inline policy document that is embedded in the specified IAM group. Policies returned by this operation are URL-encoded compliant with RFC 3986. You can use a URL decoding method to convert the policy back to plain JSON text. For example, if you use Java, you can use the decode method of the java.net.URLDecoder utility class in the Java SDK. Other languages and SDKs provide similar functionality, and some SDKs do this decoding automatically. An IAM group can also have managed policies attached to it. To retrieve a managed policy document that is attached to a group, use GetPolicy to determine the policy's default version, then use GetPolicyVersion to retrieve the policy document. For more information about policies, see Managed policies and inline policies in the IAM User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.GroupPolicy.GetGroupPolicy(new GetGroupPolicyOperationRequest
    {
        Body = new ActionGetGroupPolicyRequest
        {
            GroupName = "some example string",
            PolicyName = "some example string",
        },
    });
}
catch (ApiException<GetGroupPolicyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.GroupPolicy.GetGroupPolicyAsResult(new GetGroupPolicyOperationRequest
{
    Body = new ActionGetGroupPolicyRequest { GroupName = "some example string", PolicyName = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetGroupPolicyOperationRequest](src/AmazonIam/Requests/GroupPolicy/GetGroupPolicyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[GetGroupPolicyError](src/AmazonIam/Errors/GetGroupPolicyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetGroupPolicyError&gt;&gt; GetGroupPolicyAsResult(GetGroupPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListGroupPolicies(ListGroupPoliciesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the names of the inline policies that are embedded in the specified IAM group. An IAM group can also have managed policies attached to it. To list the managed policies that are attached to a group, use ListAttachedGroupPolicies. For more information about policies, see Managed policies and inline policies in the IAM User Guide. You can paginate the results using the MaxItems and Marker parameters. If there are no inline policies embedded with the specified group, the operation returns an empty list.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.GroupPolicy.ListGroupPolicies(new ListGroupPoliciesOperationRequest
    {
        Body = new ActionListGroupPoliciesRequest { GroupName = "some example string" },
    });
}
catch (ApiException<ListGroupPoliciesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.GroupPolicy.ListGroupPoliciesAsResult(new ListGroupPoliciesOperationRequest
{
    Body = new ActionListGroupPoliciesRequest { GroupName = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListGroupPoliciesOperationRequest](src/AmazonIam/Requests/GroupPolicy/ListGroupPoliciesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[ListGroupPoliciesError](src/AmazonIam/Errors/ListGroupPoliciesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListGroupPoliciesError&gt;&gt; ListGroupPoliciesAsResult(ListGroupPoliciesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutGroupPolicy(PutGroupPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds or updates an inline policy document that is embedded in the specified IAM group. A user can also have managed policies attached to it. To attach a managed policy to a group, use AttachGroupPolicy . To create a new managed policy, use CreatePolicy . For information about policies, see Managed policies and inline policies in the IAM User Guide. For information about the maximum number of inline policies that you can embed in a group, see IAM and STS quotas in the IAM User Guide. Because policy documents can be large, you should use POST rather than GET when calling PutGroupPolicy. For general information about using the Query API with IAM, see Making query requests in the IAM User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.GroupPolicy.PutGroupPolicy(new PutGroupPolicyOperationRequest
    {
        Body = new ActionPutGroupPolicyRequest
        {
            GroupName = "some example string",
            PolicyName = "some example string",
            PolicyDocument = "some example string",
        },
    });
}
catch (ApiException<PutGroupPolicyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.GroupPolicy.PutGroupPolicyAsResult(new PutGroupPolicyOperationRequest
{
    Body = new ActionPutGroupPolicyRequest
    {
        GroupName = "some example string",
        PolicyName = "some example string",
        PolicyDocument = "some example string",
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutGroupPolicyOperationRequest](src/AmazonIam/Requests/GroupPolicy/PutGroupPolicyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[PutGroupPolicyError](src/AmazonIam/Errors/PutGroupPolicyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, PutGroupPolicyError&gt;&gt; PutGroupPolicyAsResult(PutGroupPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Groups

> Source: [Groups](src/AmazonIam/Api/Groups.cs)

<details>
<summary><code>Task AddUserToGroup(AddUserToGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds the specified user to the specified group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Groups.AddUserToGroup(new AddUserToGroupOperationRequest
    {
        Body = new ActionAddUserToGroupRequest { GroupName = "some example string", UserName = "some example string" },
    });
}
catch (ApiException<AddUserToGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Groups.AddUserToGroupAsResult(new AddUserToGroupOperationRequest
{
    Body = new ActionAddUserToGroupRequest { GroupName = "some example string", UserName = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AddUserToGroupOperationRequest](src/AmazonIam/Requests/Groups/AddUserToGroupOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[AddUserToGroupError](src/AmazonIam/Errors/AddUserToGroupError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, AddUserToGroupError&gt;&gt; AddUserToGroupAsResult(AddUserToGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateGroup(CreateGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new group. For information about the number of groups you can create, see IAM and STS quotas in the IAM User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Groups.CreateGroup(new CreateGroupOperationRequest
    {
        Body = new ActionCreateGroupRequest { GroupName = "some example string" },
    });
}
catch (ApiException<CreateGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Groups.CreateGroupAsResult(new CreateGroupOperationRequest
{
    Body = new ActionCreateGroupRequest { GroupName = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateGroupOperationRequest](src/AmazonIam/Requests/Groups/CreateGroupOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[CreateGroupError](src/AmazonIam/Errors/CreateGroupError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateGroupError&gt;&gt; CreateGroupAsResult(CreateGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteGroup(DeleteGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified IAM group. The group must not contain any users or have any attached policies.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Groups.DeleteGroup(new DeleteGroupOperationRequest
    {
        Body = new ActionDeleteGroupRequest { GroupName = "some example string" },
    });
}
catch (ApiException<DeleteGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Groups.DeleteGroupAsResult(new DeleteGroupOperationRequest
{
    Body = new ActionDeleteGroupRequest { GroupName = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteGroupOperationRequest](src/AmazonIam/Requests/Groups/DeleteGroupOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[DeleteGroupError](src/AmazonIam/Errors/DeleteGroupError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteGroupError&gt;&gt; DeleteGroupAsResult(DeleteGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetGroup(GetGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of IAM users that are in the specified IAM group. You can paginate the results using the MaxItems and Marker parameters.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Groups.GetGroup(new GetGroupOperationRequest
    {
        Body = new ActionGetGroupRequest { GroupName = "some example string" },
    });
}
catch (ApiException<GetGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Groups.GetGroupAsResult(new GetGroupOperationRequest
{
    Body = new ActionGetGroupRequest { GroupName = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetGroupOperationRequest](src/AmazonIam/Requests/Groups/GetGroupOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[GetGroupError](src/AmazonIam/Errors/GetGroupError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetGroupError&gt;&gt; GetGroupAsResult(GetGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListGroups(ListGroupsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the IAM groups that have the specified path prefix. You can paginate the results using the MaxItems and Marker parameters.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Groups.ListGroups(new ListGroupsOperationRequest { Body = new ActionListGroupsRequest() });
}
catch (ApiException<ListGroupsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Groups.ListGroupsAsResult(new ListGroupsOperationRequest
{
    Body = new ActionListGroupsRequest(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListGroupsOperationRequest](src/AmazonIam/Requests/Groups/ListGroupsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[ListGroupsError](src/AmazonIam/Errors/ListGroupsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListGroupsError&gt;&gt; ListGroupsAsResult(ListGroupsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListGroupsForUser(ListGroupsForUserOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the IAM groups that the specified IAM user belongs to. You can paginate the results using the MaxItems and Marker parameters.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Groups.ListGroupsForUser(new ListGroupsForUserOperationRequest
    {
        Body = new ActionListGroupsForUserRequest { UserName = "some example string" },
    });
}
catch (ApiException<ListGroupsForUserError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Groups.ListGroupsForUserAsResult(new ListGroupsForUserOperationRequest
{
    Body = new ActionListGroupsForUserRequest { UserName = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListGroupsForUserOperationRequest](src/AmazonIam/Requests/Groups/ListGroupsForUserOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[ListGroupsForUserError](src/AmazonIam/Errors/ListGroupsForUserError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListGroupsForUserError&gt;&gt; ListGroupsForUserAsResult(ListGroupsForUserOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RemoveUserFromGroup(RemoveUserFromGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes the specified user from the specified group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Groups.RemoveUserFromGroup(new RemoveUserFromGroupOperationRequest
    {
        Body = new ActionRemoveUserFromGroupRequest
        {
            GroupName = "some example string",
            UserName = "some example string",
        },
    });
}
catch (ApiException<RemoveUserFromGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Groups.RemoveUserFromGroupAsResult(new RemoveUserFromGroupOperationRequest
{
    Body = new ActionRemoveUserFromGroupRequest { GroupName = "some example string", UserName = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RemoveUserFromGroupOperationRequest](src/AmazonIam/Requests/Groups/RemoveUserFromGroupOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[RemoveUserFromGroupError](src/AmazonIam/Errors/RemoveUserFromGroupError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, RemoveUserFromGroupError&gt;&gt; RemoveUserFromGroupAsResult(RemoveUserFromGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateGroup(UpdateGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the name and/or the path of the specified IAM group. You should understand the implications of changing a group's path or name. For more information, see Renaming users and groups in the IAM User Guide. The person making the request (the principal), must have permission to change the role group with the old name and the new name. For example, to change the group named Managers to MGRs, the principal must have a policy that allows them to update both groups. If the principal has permission to update the Managers group, but not the MGRs group, then the update fails. For more information about permissions, see Access management.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Groups.UpdateGroup(new UpdateGroupOperationRequest
    {
        Body = new ActionUpdateGroupRequest { GroupName = "some example string" },
    });
}
catch (ApiException<UpdateGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Groups.UpdateGroupAsResult(new UpdateGroupOperationRequest
{
    Body = new ActionUpdateGroupRequest { GroupName = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateGroupOperationRequest](src/AmazonIam/Requests/Groups/UpdateGroupOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[UpdateGroupError](src/AmazonIam/Errors/UpdateGroupError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UpdateGroupError&gt;&gt; UpdateGroupAsResult(UpdateGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## InstanceProfileApi

> Source: [InstanceProfileApi](src/AmazonIam/Api/InstanceProfileApi.cs)

<details>
<summary><code>Task CreateInstanceProfile(CreateInstanceProfileOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new instance profile. For information about instance profiles, see Using roles for applications on Amazon EC2 in the IAM User Guide, and Instance profiles in the Amazon EC2 User Guide. For information about the number of instance profiles you can create, see IAM object quotas in the IAM User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.InstanceProfileApi.CreateInstanceProfile(new CreateInstanceProfileOperationRequest
    {
        Body = new ActionCreateInstanceProfileRequest { InstanceProfileName = "some example string" },
    });
}
catch (ApiException<CreateInstanceProfileError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.InstanceProfileApi.CreateInstanceProfileAsResult(new CreateInstanceProfileOperationRequest
{
    Body = new ActionCreateInstanceProfileRequest { InstanceProfileName = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateInstanceProfileOperationRequest](src/AmazonIam/Requests/InstanceProfileApi/CreateInstanceProfileOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[CreateInstanceProfileError](src/AmazonIam/Errors/CreateInstanceProfileError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateInstanceProfileError&gt;&gt; CreateInstanceProfileAsResult(CreateInstanceProfileOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteInstanceProfile(DeleteInstanceProfileOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified instance profile. The instance profile must not have an associated role. Make sure that you do not have any Amazon EC2 instances running with the instance profile you are about to delete. Deleting a role or instance profile that is associated with a running instance will break any applications running on the instance. For more information about instance profiles, see Using instance profiles in the IAM User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.InstanceProfileApi.DeleteInstanceProfile(new DeleteInstanceProfileOperationRequest
    {
        Body = new ActionDeleteInstanceProfileRequest { InstanceProfileName = "some example string" },
    });
}
catch (ApiException<DeleteInstanceProfileError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.InstanceProfileApi.DeleteInstanceProfileAsResult(new DeleteInstanceProfileOperationRequest
{
    Body = new ActionDeleteInstanceProfileRequest { InstanceProfileName = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteInstanceProfileOperationRequest](src/AmazonIam/Requests/InstanceProfileApi/DeleteInstanceProfileOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[DeleteInstanceProfileError](src/AmazonIam/Errors/DeleteInstanceProfileError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteInstanceProfileError&gt;&gt; DeleteInstanceProfileAsResult(DeleteInstanceProfileOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetInstanceProfile(GetInstanceProfileOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about the specified instance profile, including the instance profile's path, GUID, ARN, and role. For more information about instance profiles, see Using instance profiles in the IAM User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.InstanceProfileApi.GetInstanceProfile(new GetInstanceProfileOperationRequest
    {
        Body = new ActionGetInstanceProfileRequest { InstanceProfileName = "some example string" },
    });
}
catch (ApiException<GetInstanceProfileError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.InstanceProfileApi.GetInstanceProfileAsResult(new GetInstanceProfileOperationRequest
{
    Body = new ActionGetInstanceProfileRequest { InstanceProfileName = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetInstanceProfileOperationRequest](src/AmazonIam/Requests/InstanceProfileApi/GetInstanceProfileOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[GetInstanceProfileError](src/AmazonIam/Errors/GetInstanceProfileError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetInstanceProfileError&gt;&gt; GetInstanceProfileAsResult(GetInstanceProfileOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListInstanceProfiles(ListInstanceProfilesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the instance profiles that have the specified path prefix. If there are none, the operation returns an empty list. For more information about instance profiles, see Using instance profiles in the IAM User Guide. IAM resource-listing operations return a subset of the available attributes for the resource. For example, this operation does not return tags, even though they are an attribute of the returned object. To view all of the information for an instance profile, see GetInstanceProfile. You can paginate the results using the MaxItems and Marker parameters.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.InstanceProfileApi.ListInstanceProfiles(new ListInstanceProfilesOperationRequest
    {
        Body = new ActionListInstanceProfilesRequest(),
    });
}
catch (ApiException<ListInstanceProfilesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.InstanceProfileApi.ListInstanceProfilesAsResult(new ListInstanceProfilesOperationRequest
{
    Body = new ActionListInstanceProfilesRequest(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListInstanceProfilesOperationRequest](src/AmazonIam/Requests/InstanceProfileApi/ListInstanceProfilesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[ListInstanceProfilesError](src/AmazonIam/Errors/ListInstanceProfilesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListInstanceProfilesError&gt;&gt; ListInstanceProfilesAsResult(ListInstanceProfilesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListInstanceProfilesForRole(ListInstanceProfilesForRoleOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the instance profiles that have the specified associated IAM role. If there are none, the operation returns an empty list. For more information about instance profiles, go to Using instance profiles in the IAM User Guide. You can paginate the results using the MaxItems and Marker parameters.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.InstanceProfileApi.ListInstanceProfilesForRole(new ListInstanceProfilesForRoleOperationRequest
    {
        Body = new ActionListInstanceProfilesForRoleRequest { RoleName = "some example string" },
    });
}
catch (ApiException<ListInstanceProfilesForRoleError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.InstanceProfileApi.ListInstanceProfilesForRoleAsResult(
    new ListInstanceProfilesForRoleOperationRequest
    {
        Body = new ActionListInstanceProfilesForRoleRequest { RoleName = "some example string" },
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListInstanceProfilesForRoleOperationRequest](src/AmazonIam/Requests/InstanceProfileApi/ListInstanceProfilesForRoleOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[ListInstanceProfilesForRoleError](src/AmazonIam/Errors/ListInstanceProfilesForRoleError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListInstanceProfilesForRoleError&gt;&gt; ListInstanceProfilesForRoleAsResult(ListInstanceProfilesForRoleOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task TagInstanceProfile(TagInstanceProfileOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds one or more tags to an IAM instance profile. If a tag with the same key name already exists, then that tag is overwritten with the new value. Each tag consists of a key name and an associated value. By assigning tags to your resources, you can do the following: Administrative grouping and discovery - Attach tags to resources to aid in organization and search. For example, you could search for all resources with the key name Project and the value MyImportantProject. Or search for all resources with the key name Cost Center and the value 41200. Access control - Include tags in IAM user-based and resource-based policies. You can use tags to restrict access to only an IAM instance profile that has a specified tag attached. For examples of policies that show how to use tags to control access, see Control access using IAM tags in the IAM User Guide. If any one of the tags is invalid or if you exceed the allowed maximum number of tags, then the entire request fails and the resource is not created. For more information about tagging, see Tagging IAM resources in the IAM User Guide. Amazon Web Services always interprets the tag Value as a single string. If you need to store an array, y

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.InstanceProfileApi.TagInstanceProfile(new TagInstanceProfileOperationRequest
    {
        Body = new ActionTagInstanceProfileRequest
        {
            InstanceProfileName = "some example string",
            Tags = [new Tag { Key = "some example string", Value = "some example string" }],
        },
    });
}
catch (ApiException<TagInstanceProfileError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.InstanceProfileApi.TagInstanceProfileAsResult(new TagInstanceProfileOperationRequest
{
    Body = new ActionTagInstanceProfileRequest
    {
        InstanceProfileName = "some example string",
        Tags = [new Tag { Key = "some example string", Value = "some example string" }],
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TagInstanceProfileOperationRequest](src/AmazonIam/Requests/InstanceProfileApi/TagInstanceProfileOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[TagInstanceProfileError](src/AmazonIam/Errors/TagInstanceProfileError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, TagInstanceProfileError&gt;&gt; TagInstanceProfileAsResult(TagInstanceProfileOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UntagInstanceProfile(UntagInstanceProfileOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes the specified tags from the IAM instance profile. For more information about tagging, see Tagging IAM resources in the IAM User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.InstanceProfileApi.UntagInstanceProfile(new UntagInstanceProfileOperationRequest
    {
        Body = new ActionUntagInstanceProfileRequest
        {
            InstanceProfileName = "some example string",
            TagKeys = ["some example string"],
        },
    });
}
catch (ApiException<UntagInstanceProfileError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.InstanceProfileApi.UntagInstanceProfileAsResult(new UntagInstanceProfileOperationRequest
{
    Body = new ActionUntagInstanceProfileRequest
    {
        InstanceProfileName = "some example string",
        TagKeys = ["some example string"],
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UntagInstanceProfileOperationRequest](src/AmazonIam/Requests/InstanceProfileApi/UntagInstanceProfileOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[UntagInstanceProfileError](src/AmazonIam/Errors/UntagInstanceProfileError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UntagInstanceProfileError&gt;&gt; UntagInstanceProfileAsResult(UntagInstanceProfileOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## LoginProfileApi

> Source: [LoginProfileApi](src/AmazonIam/Api/LoginProfileApi.cs)

<details>
<summary><code>Task CreateLoginProfile(CreateLoginProfileOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a password for the specified IAM user. A password allows an IAM user to access Amazon Web Services services through the Amazon Web Services Management Console. You can use the CLI, the Amazon Web Services API, or the Users page in the IAM console to create a password for any IAM user. Use ChangePassword to update your own existing password in the My Security Credentials page in the Amazon Web Services Management Console. For more information about managing passwords, see Managing passwords in the IAM User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.LoginProfileApi.CreateLoginProfile(new CreateLoginProfileOperationRequest
    {
        Body = new ActionCreateLoginProfileRequest(),
    });
}
catch (ApiException<CreateLoginProfileError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.LoginProfileApi.CreateLoginProfileAsResult(new CreateLoginProfileOperationRequest
{
    Body = new ActionCreateLoginProfileRequest(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateLoginProfileOperationRequest](src/AmazonIam/Requests/LoginProfileApi/CreateLoginProfileOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[CreateLoginProfileError](src/AmazonIam/Errors/CreateLoginProfileError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateLoginProfileError&gt;&gt; CreateLoginProfileAsResult(CreateLoginProfileOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteLoginProfile(DeleteLoginProfileOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the password for the specified IAM user or root user, For more information, see Managing passwords for IAM users. You can use the CLI, the Amazon Web Services API, or the Users page in the IAM console to delete a password for any IAM user. You can use ChangePassword to update, but not delete, your own password in the My Security Credentials page in the Amazon Web Services Management Console. Deleting a user's password does not prevent a user from accessing Amazon Web Services through the command line interface or the API. To prevent all user access, you must also either make any access keys inactive or delete them. For more information about making keys inactive or deleting them, see UpdateAccessKey and DeleteAccessKey.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.LoginProfileApi.DeleteLoginProfile(new DeleteLoginProfileOperationRequest
    {
        Body = new ActionDeleteLoginProfileRequest(),
    });
}
catch (ApiException<DeleteLoginProfileError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.LoginProfileApi.DeleteLoginProfileAsResult(new DeleteLoginProfileOperationRequest
{
    Body = new ActionDeleteLoginProfileRequest(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteLoginProfileOperationRequest](src/AmazonIam/Requests/LoginProfileApi/DeleteLoginProfileOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[DeleteLoginProfileError](src/AmazonIam/Errors/DeleteLoginProfileError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteLoginProfileError&gt;&gt; DeleteLoginProfileAsResult(DeleteLoginProfileOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetLoginProfile(GetLoginProfileOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the user name for the specified IAM user. A login profile is created when you create a password for the user to access the Amazon Web Services Management Console. If the user does not exist or does not have a password, the operation returns a 404 (NoSuchEntity) error. If you create an IAM user with access to the console, the CreateDate reflects the date you created the initial password for the user. If you create an IAM user with programmatic access, and then later add a password for the user to access the Amazon Web Services Management Console, the CreateDate reflects the initial password creation date. A user with programmatic access does not have a login profile unless you create a password for the user to access the Amazon Web Services Management Console.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.LoginProfileApi.GetLoginProfile(new GetLoginProfileOperationRequest
    {
        Body = new ActionGetLoginProfileRequest(),
    });
}
catch (ApiException<GetLoginProfileError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.LoginProfileApi.GetLoginProfileAsResult(new GetLoginProfileOperationRequest
{
    Body = new ActionGetLoginProfileRequest(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetLoginProfileOperationRequest](src/AmazonIam/Requests/LoginProfileApi/GetLoginProfileOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[GetLoginProfileError](src/AmazonIam/Errors/GetLoginProfileError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetLoginProfileError&gt;&gt; GetLoginProfileAsResult(GetLoginProfileOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateLoginProfile(UpdateLoginProfileOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Changes the password for the specified IAM user. You can use the CLI, the Amazon Web Services API, or the Users page in the IAM console to change the password for any IAM user. Use ChangePassword to change your own password in the My Security Credentials page in the Amazon Web Services Management Console. For more information about modifying passwords, see Managing passwords in the IAM User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.LoginProfileApi.UpdateLoginProfile(new UpdateLoginProfileOperationRequest
    {
        Body = new ActionUpdateLoginProfileRequest { UserName = "some example string" },
    });
}
catch (ApiException<UpdateLoginProfileError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.LoginProfileApi.UpdateLoginProfileAsResult(new UpdateLoginProfileOperationRequest
{
    Body = new ActionUpdateLoginProfileRequest { UserName = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateLoginProfileOperationRequest](src/AmazonIam/Requests/LoginProfileApi/UpdateLoginProfileOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[UpdateLoginProfileError](src/AmazonIam/Errors/UpdateLoginProfileError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UpdateLoginProfileError&gt;&gt; UpdateLoginProfileAsResult(UpdateLoginProfileOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## MfaDeviceApi

> Source: [MfaDeviceApi](src/AmazonIam/Api/MfaDeviceApi.cs)

<details>
<summary><code>Task EnableMfaDevice(EnableMfaDeviceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Enables the specified MFA device and associates it with the specified IAM user. When enabled, the MFA device is required for every subsequent login by the IAM user associated with the device.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.MfaDeviceApi.EnableMfaDevice(new EnableMfaDeviceOperationRequest
    {
        Body = new ActionEnableMfaDeviceRequest
        {
            UserName = "some example string",
            SerialNumber = "some example string",
            AuthenticationCode1 = "some example string",
            AuthenticationCode2 = "some example string",
        },
    });
}
catch (ApiException<EnableMfaDeviceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.MfaDeviceApi.EnableMfaDeviceAsResult(new EnableMfaDeviceOperationRequest
{
    Body = new ActionEnableMfaDeviceRequest
    {
        UserName = "some example string",
        SerialNumber = "some example string",
        AuthenticationCode1 = "some example string",
        AuthenticationCode2 = "some example string",
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[EnableMfaDeviceOperationRequest](src/AmazonIam/Requests/MfaDeviceApi/EnableMfaDeviceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[EnableMfaDeviceError](src/AmazonIam/Errors/EnableMfaDeviceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, EnableMfaDeviceError&gt;&gt; EnableMfaDeviceAsResult(EnableMfaDeviceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetMfaDevice(GetMfaDeviceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about an MFA device for a specified user.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.MfaDeviceApi.GetMfaDevice(new GetMfaDeviceOperationRequest
    {
        Body = new ActionGetMfaDeviceRequest { SerialNumber = "some example string" },
    });
}
catch (ApiException<GetMfaDeviceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.MfaDeviceApi.GetMfaDeviceAsResult(new GetMfaDeviceOperationRequest
{
    Body = new ActionGetMfaDeviceRequest { SerialNumber = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetMfaDeviceOperationRequest](src/AmazonIam/Requests/MfaDeviceApi/GetMfaDeviceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[GetMfaDeviceError](src/AmazonIam/Errors/GetMfaDeviceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetMfaDeviceError&gt;&gt; GetMfaDeviceAsResult(GetMfaDeviceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListMfaDevices(ListMfaDevicesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the MFA devices for an IAM user. If the request includes a IAM user name, then this operation lists all the MFA devices associated with the specified user. If you do not specify a user name, IAM determines the user name implicitly based on the Amazon Web Services access key ID signing the request for this operation. You can paginate the results using the MaxItems and Marker parameters.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.MfaDeviceApi.ListMfaDevices(new ListMfaDevicesOperationRequest
    {
        Body = new ActionListMfaDevicesRequest(),
    });
}
catch (ApiException<ListMfaDevicesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.MfaDeviceApi.ListMfaDevicesAsResult(new ListMfaDevicesOperationRequest
{
    Body = new ActionListMfaDevicesRequest(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListMfaDevicesOperationRequest](src/AmazonIam/Requests/MfaDeviceApi/ListMfaDevicesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[ListMfaDevicesError](src/AmazonIam/Errors/ListMfaDevicesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListMfaDevicesError&gt;&gt; ListMfaDevicesAsResult(ListMfaDevicesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task TagMfaDevice(TagMfaDeviceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds one or more tags to an IAM virtual multi-factor authentication (MFA) device. If a tag with the same key name already exists, then that tag is overwritten with the new value. A tag consists of a key name and an associated value. By assigning tags to your resources, you can do the following: Administrative grouping and discovery - Attach tags to resources to aid in organization and search. For example, you could search for all resources with the key name Project and the value MyImportantProject. Or search for all resources with the key name Cost Center and the value 41200. Access control - Include tags in IAM user-based and resource-based policies. You can use tags to restrict access to only an IAM virtual MFA device that has a specified tag attached. For examples of policies that show how to use tags to control access, see Control access using IAM tags in the IAM User Guide. If any one of the tags is invalid or if you exceed the allowed maximum number of tags, then the entire request fails and the resource is not created. For more information about tagging, see Tagging IAM resources in the IAM User Guide. Amazon Web Services always interprets the tag Value as a single string. I

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.MfaDeviceApi.TagMfaDevice(new TagMfaDeviceOperationRequest
    {
        Body = new ActionTagMfaDeviceRequest
        {
            SerialNumber = "some example string",
            Tags = [new Tag { Key = "some example string", Value = "some example string" }],
        },
    });
}
catch (ApiException<TagMfaDeviceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.MfaDeviceApi.TagMfaDeviceAsResult(new TagMfaDeviceOperationRequest
{
    Body = new ActionTagMfaDeviceRequest
    {
        SerialNumber = "some example string",
        Tags = [new Tag { Key = "some example string", Value = "some example string" }],
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TagMfaDeviceOperationRequest](src/AmazonIam/Requests/MfaDeviceApi/TagMfaDeviceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[TagMfaDeviceError](src/AmazonIam/Errors/TagMfaDeviceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, TagMfaDeviceError&gt;&gt; TagMfaDeviceAsResult(TagMfaDeviceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UntagMfaDevice(UntagMfaDeviceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes the specified tags from the IAM virtual multi-factor authentication (MFA) device. For more information about tagging, see Tagging IAM resources in the IAM User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.MfaDeviceApi.UntagMfaDevice(new UntagMfaDeviceOperationRequest
    {
        Body = new ActionUntagMfaDeviceRequest
        {
            SerialNumber = "some example string",
            TagKeys = ["some example string"],
        },
    });
}
catch (ApiException<UntagMfaDeviceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.MfaDeviceApi.UntagMfaDeviceAsResult(new UntagMfaDeviceOperationRequest
{
    Body = new ActionUntagMfaDeviceRequest { SerialNumber = "some example string", TagKeys = ["some example string"] },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UntagMfaDeviceOperationRequest](src/AmazonIam/Requests/MfaDeviceApi/UntagMfaDeviceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[UntagMfaDeviceError](src/AmazonIam/Errors/UntagMfaDeviceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UntagMfaDeviceError&gt;&gt; UntagMfaDeviceAsResult(UntagMfaDeviceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## OpenIdConnectProvider

> Source: [OpenIdConnectProvider](src/AmazonIam/Api/OpenIdConnectProvider.cs)

<details>
<summary><code>Task CreateOpenIdConnectProvider(CreateOpenIdConnectProviderOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an IAM entity to describe an identity provider (IdP) that supports OpenID Connect (OIDC). The OIDC provider that you create with this operation can be used as a principal in a role's trust policy. Such a policy establishes a trust relationship between Amazon Web Services and the OIDC provider. If you are using an OIDC identity provider from Google, Facebook, or Amazon Cognito, you don't need to create a separate IAM identity provider. These OIDC identity providers are already built-in to Amazon Web Services and are available for your use. Instead, you can move directly to creating new roles using your identity provider. To learn more, see Creating a role for web identity or OpenID connect federation in the IAM User Guide. When you create the IAM OIDC provider, you specify the following: The URL of the OIDC identity provider (IdP) to trust A list of client IDs (also known as audiences) that identify the application or applications allowed to authenticate using the OIDC provider A list of tags that are attached to the specified IAM OIDC provider A list of thumbprints of one or more server certificates that the IdP uses You get all of this information from the OIDC IdP you wan

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.OpenIdConnectProvider.CreateOpenIdConnectProvider(new CreateOpenIdConnectProviderOperationRequest
    {
        Body = new ActionCreateOpenIdConnectProviderRequest { Url = "some example string" },
    });
}
catch (ApiException<CreateOpenIdConnectProviderError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.OpenIdConnectProvider.CreateOpenIdConnectProviderAsResult(
    new CreateOpenIdConnectProviderOperationRequest
    {
        Body = new ActionCreateOpenIdConnectProviderRequest { Url = "some example string" },
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateOpenIdConnectProviderOperationRequest](src/AmazonIam/Requests/OpenIdConnectProvider/CreateOpenIdConnectProviderOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[CreateOpenIdConnectProviderError](src/AmazonIam/Errors/CreateOpenIdConnectProviderError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateOpenIdConnectProviderError&gt;&gt; CreateOpenIdConnectProviderAsResult(CreateOpenIdConnectProviderOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteOpenIdConnectProvider(DeleteOpenIdConnectProviderOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an OpenID Connect identity provider (IdP) resource object in IAM. Deleting an IAM OIDC provider resource does not update any roles that reference the provider as a principal in their trust policies. Any attempt to assume a role that references a deleted provider fails. This operation is idempotent; it does not fail or return an error if you call the operation for a provider that does not exist.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.OpenIdConnectProvider.DeleteOpenIdConnectProvider(new DeleteOpenIdConnectProviderOperationRequest
    {
        Body = new ActionDeleteOpenIdConnectProviderRequest { OpenIdConnectProviderArn = "some example string" },
    });
}
catch (ApiException<DeleteOpenIdConnectProviderError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.OpenIdConnectProvider.DeleteOpenIdConnectProviderAsResult(
    new DeleteOpenIdConnectProviderOperationRequest
    {
        Body = new ActionDeleteOpenIdConnectProviderRequest { OpenIdConnectProviderArn = "some example string" },
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteOpenIdConnectProviderOperationRequest](src/AmazonIam/Requests/OpenIdConnectProvider/DeleteOpenIdConnectProviderOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[DeleteOpenIdConnectProviderError](src/AmazonIam/Errors/DeleteOpenIdConnectProviderError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteOpenIdConnectProviderError&gt;&gt; DeleteOpenIdConnectProviderAsResult(DeleteOpenIdConnectProviderOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetOpenIdConnectProvider(GetOpenIdConnectProviderOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about the specified OpenID Connect (OIDC) provider resource object in IAM.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.OpenIdConnectProvider.GetOpenIdConnectProvider(new GetOpenIdConnectProviderOperationRequest
    {
        Body = new ActionGetOpenIdConnectProviderRequest { OpenIdConnectProviderArn = "some example string" },
    });
}
catch (ApiException<GetOpenIdConnectProviderError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.OpenIdConnectProvider.GetOpenIdConnectProviderAsResult(
    new GetOpenIdConnectProviderOperationRequest
    {
        Body = new ActionGetOpenIdConnectProviderRequest { OpenIdConnectProviderArn = "some example string" },
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetOpenIdConnectProviderOperationRequest](src/AmazonIam/Requests/OpenIdConnectProvider/GetOpenIdConnectProviderOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[GetOpenIdConnectProviderError](src/AmazonIam/Errors/GetOpenIdConnectProviderError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetOpenIdConnectProviderError&gt;&gt; GetOpenIdConnectProviderAsResult(GetOpenIdConnectProviderOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListOpenIdConnectProviders(ListOpenIdConnectProvidersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists information about the IAM OpenID Connect (OIDC) provider resource objects defined in the Amazon Web Services account. IAM resource-listing operations return a subset of the available attributes for the resource. For example, this operation does not return tags, even though they are an attribute of the returned object. To view all of the information for an OIDC provider, see GetOpenIDConnectProvider.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.OpenIdConnectProvider.ListOpenIdConnectProviders(new ListOpenIdConnectProvidersRequest
    {
        Body = new ActionListOpenIdConnectProvidersRequest(),
    });
}
catch (ApiException<ListOpenIdConnectProvidersError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.OpenIdConnectProvider.ListOpenIdConnectProvidersAsResult(new ListOpenIdConnectProvidersRequest
{
    Body = new ActionListOpenIdConnectProvidersRequest(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListOpenIdConnectProvidersRequest](src/AmazonIam/Requests/OpenIdConnectProvider/ListOpenIdConnectProvidersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[ListOpenIdConnectProvidersError](src/AmazonIam/Errors/ListOpenIdConnectProvidersError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListOpenIdConnectProvidersError&gt;&gt; ListOpenIdConnectProvidersAsResult(ListOpenIdConnectProvidersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task TagOpenIdConnectProvider(TagOpenIdConnectProviderOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds one or more tags to an OpenID Connect (OIDC)-compatible identity provider. For more information about these providers, see About web identity federation. If a tag with the same key name already exists, then that tag is overwritten with the new value. A tag consists of a key name and an associated value. By assigning tags to your resources, you can do the following: Administrative grouping and discovery - Attach tags to resources to aid in organization and search. For example, you could search for all resources with the key name Project and the value MyImportantProject. Or search for all resources with the key name Cost Center and the value 41200. Access control - Include tags in IAM identity-based and resource-based policies. You can use tags to restrict access to only an OIDC provider that has a specified tag attached. For examples of policies that show how to use tags to control access, see Control access using IAM tags in the IAM User Guide. If any one of the tags is invalid or if you exceed the allowed maximum number of tags, then the entire request fails and the resource is not created. For more information about tagging, see Tagging IAM resources in the IAM User Guide. A

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.OpenIdConnectProvider.TagOpenIdConnectProvider(new TagOpenIdConnectProviderOperationRequest
    {
        Body = new ActionTagOpenIdConnectProviderRequest
        {
            OpenIdConnectProviderArn = "some example string",
            Tags = [new Tag { Key = "some example string", Value = "some example string" }],
        },
    });
}
catch (ApiException<TagOpenIdConnectProviderError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.OpenIdConnectProvider.TagOpenIdConnectProviderAsResult(
    new TagOpenIdConnectProviderOperationRequest
    {
        Body = new ActionTagOpenIdConnectProviderRequest
        {
            OpenIdConnectProviderArn = "some example string",
            Tags = [new Tag { Key = "some example string", Value = "some example string" }],
        },
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TagOpenIdConnectProviderOperationRequest](src/AmazonIam/Requests/OpenIdConnectProvider/TagOpenIdConnectProviderOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[TagOpenIdConnectProviderError](src/AmazonIam/Errors/TagOpenIdConnectProviderError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, TagOpenIdConnectProviderError&gt;&gt; TagOpenIdConnectProviderAsResult(TagOpenIdConnectProviderOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UntagOpenIdConnectProvider(UntagOpenIdConnectProviderOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes the specified tags from the specified OpenID Connect (OIDC)-compatible identity provider in IAM. For more information about OIDC providers, see About web identity federation. For more information about tagging, see Tagging IAM resources in the IAM User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.OpenIdConnectProvider.UntagOpenIdConnectProvider(new UntagOpenIdConnectProviderOperationRequest
    {
        Body = new ActionUntagOpenIdConnectProviderRequest
        {
            OpenIdConnectProviderArn = "some example string",
            TagKeys = ["some example string"],
        },
    });
}
catch (ApiException<UntagOpenIdConnectProviderError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.OpenIdConnectProvider.UntagOpenIdConnectProviderAsResult(
    new UntagOpenIdConnectProviderOperationRequest
    {
        Body = new ActionUntagOpenIdConnectProviderRequest
        {
            OpenIdConnectProviderArn = "some example string",
            TagKeys = ["some example string"],
        },
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UntagOpenIdConnectProviderOperationRequest](src/AmazonIam/Requests/OpenIdConnectProvider/UntagOpenIdConnectProviderOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[UntagOpenIdConnectProviderError](src/AmazonIam/Errors/UntagOpenIdConnectProviderError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UntagOpenIdConnectProviderError&gt;&gt; UntagOpenIdConnectProviderAsResult(UntagOpenIdConnectProviderOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Operations

> Source: [Operations](src/AmazonIam/Api/Operations.cs)

<details>
<summary><code>Task AcquireRole(AcquireRoleOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an IAM role from the specified role template. The new role takes its configuration—including its name, path, trust policy, inline and managed policies, permissions boundary, tags, and maximum session duration—from the role template version that you specify. For more information about roles, see IAM roles in the IAM User Guide. If the template version defines parameters, use the ReplacementValues parameter to supply the values that the service substitutes into the role during creation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.AcquireRole(new AcquireRoleOperationRequest
    {
        Body = new ActionAcquireRoleRequest { TemplateArn = "some example string" },
    });
}
catch (ApiException<AcquireRoleError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.AcquireRoleAsResult(new AcquireRoleOperationRequest
{
    Body = new ActionAcquireRoleRequest { TemplateArn = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AcquireRoleOperationRequest](src/AmazonIam/Requests/Operations/AcquireRoleOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[AcquireRoleError](src/AmazonIam/Errors/AcquireRoleError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, AcquireRoleError&gt;&gt; AcquireRoleAsResult(AcquireRoleOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task AddClientIdToOpenIdConnectProvider(AddClientIdToOpenIdConnectProviderOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds a new client ID (also known as audience) to the list of client IDs already registered for the specified IAM OpenID Connect (OIDC) provider resource. This operation is idempotent; it does not fail or return an error if you add an existing client ID to the provider.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.AddClientIdToOpenIdConnectProvider(new AddClientIdToOpenIdConnectProviderOperationRequest
    {
        Body = new ActionAddClientIdToOpenIdConnectProviderRequest
        {
            OpenIdConnectProviderArn = "some example string",
            ClientId = "some example string",
        },
    });
}
catch (ApiException<AddClientIdToOpenIdConnectProviderError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.AddClientIdToOpenIdConnectProviderAsResult(
    new AddClientIdToOpenIdConnectProviderOperationRequest
    {
        Body = new ActionAddClientIdToOpenIdConnectProviderRequest
        {
            OpenIdConnectProviderArn = "some example string",
            ClientId = "some example string",
        },
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AddClientIdToOpenIdConnectProviderOperationRequest](src/AmazonIam/Requests/Operations/AddClientIdToOpenIdConnectProviderOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[AddClientIdToOpenIdConnectProviderError](src/AmazonIam/Errors/AddClientIdToOpenIdConnectProviderError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, AddClientIdToOpenIdConnectProviderError&gt;&gt; AddClientIdToOpenIdConnectProviderAsResult(AddClientIdToOpenIdConnectProviderOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task AssumeRole(AssumeRoleOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a set of temporary security credentials that you can use to access Amazon Web Services resources. These temporary credentials consist of an access key ID, a secret access key, and a security token. Typically, you use AssumeRole within your account or for cross-account access. For a comparison of AssumeRole with other API operations that produce temporary credentials, see Requesting Temporary Security Credentials and Compare STS credentials in the IAM User Guide. Permissions The temporary security credentials created by AssumeRole can be used to make API calls to any Amazon Web Services service with the following exception: You cannot call the Amazon Web Services STS GetFederationToken or GetSessionToken API operations. (Optional) You can pass inline or managed session policies to this operation. You can pass a single JSON policy document to use as an inline session policy. You can also specify up to 10 managed policy Amazon Resource Names (ARNs) to use as managed session policies. The plaintext that you use for both inline and managed session policies can't exceed 2,048 characters. Passing policies to this operation returns new temporary credentials. The resulting session's

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.AssumeRole(new AssumeRoleOperationRequest
    {
        Body = new ActionAssumeRoleRequest { RoleArn = "some example string", RoleSessionName = "some example string" },
    });
}
catch (ApiException<AssumeRoleError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.AssumeRoleAsResult(new AssumeRoleOperationRequest
{
    Body = new ActionAssumeRoleRequest { RoleArn = "some example string", RoleSessionName = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AssumeRoleOperationRequest](src/AmazonIam/Requests/Operations/AssumeRoleOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[AssumeRoleError](src/AmazonIam/Errors/AssumeRoleError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, AssumeRoleError&gt;&gt; AssumeRoleAsResult(AssumeRoleOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task AssumeRoleWithSaml(AssumeRoleWithSamlOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a set of temporary security credentials for users who have been authenticated via a SAML authentication response. This operation provides a mechanism for tying an enterprise identity store or directory to role-based Amazon Web Services access without user-specific credentials or configuration. For a comparison of AssumeRoleWithSAML with the other API operations that produce temporary credentials, see Requesting Temporary Security Credentials and Compare STS credentials in the IAM User Guide. The temporary security credentials returned by this operation consist of an access key ID, a secret access key, and a security token. Applications can use these temporary security credentials to sign calls to Amazon Web Services services. AssumeRoleWithSAML will not work on IAM Identity Center managed roles. These roles' names start with AWSReservedSSO_. Session Duration By default, the temporary security credentials created by AssumeRoleWithSAML last for one hour. However, you can use the optional DurationSeconds parameter to specify the duration of your session. Your role session lasts for the duration that you specify, or until the time specified in the SAML authentication response's

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.AssumeRoleWithSaml(new AssumeRoleWithSamlOperationRequest
    {
        Body = new ActionAssumeRoleWithSamlRequest
        {
            RoleArn = "some example string",
            PrincipalArn = "some example string",
            SamlAssertion = "some example string",
        },
    });
}
catch (ApiException<AssumeRoleWithSamlError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.AssumeRoleWithSamlAsResult(new AssumeRoleWithSamlOperationRequest
{
    Body = new ActionAssumeRoleWithSamlRequest
    {
        RoleArn = "some example string",
        PrincipalArn = "some example string",
        SamlAssertion = "some example string",
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AssumeRoleWithSamlOperationRequest](src/AmazonIam/Requests/Operations/AssumeRoleWithSamlOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[AssumeRoleWithSamlError](src/AmazonIam/Errors/AssumeRoleWithSamlError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, AssumeRoleWithSamlError&gt;&gt; AssumeRoleWithSamlAsResult(AssumeRoleWithSamlOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task AssumeRoleWithWebIdentity(AssumeRoleWithWebIdentityOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a set of temporary security credentials for users who have been authenticated in a mobile or web application with a web identity provider. Example providers include the OAuth 2.0 providers Login with Amazon and Facebook, or any OpenID Connect-compatible identity provider such as Google or Amazon Cognito federated identities. For mobile applications, we recommend that you use Amazon Cognito. You can use Amazon Cognito with the Amazon Web Services SDK for iOS Developer Guide and the Amazon Web Services SDK for Android Developer Guide to uniquely identify a user. You can also supply the user with a consistent identity throughout the lifetime of an application. To learn more about Amazon Cognito, see Amazon Cognito identity pools in Amazon Cognito Developer Guide. Calling AssumeRoleWithWebIdentity does not require the use of Amazon Web Services security credentials. Therefore, you can distribute an application (for example, on mobile devices) that requests temporary security credentials without including long-term Amazon Web Services credentials in the application. You also don't need to deploy server-based proxy services that use long-term Amazon Web Services credentials. Inst

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.AssumeRoleWithWebIdentity(new AssumeRoleWithWebIdentityOperationRequest
    {
        Body = new ActionAssumeRoleWithWebIdentityRequest
        {
            RoleArn = "some example string",
            RoleSessionName = "some example string",
            WebIdentityToken = "some example string",
        },
    });
}
catch (ApiException<AssumeRoleWithWebIdentityError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.AssumeRoleWithWebIdentityAsResult(new AssumeRoleWithWebIdentityOperationRequest
{
    Body = new ActionAssumeRoleWithWebIdentityRequest
    {
        RoleArn = "some example string",
        RoleSessionName = "some example string",
        WebIdentityToken = "some example string",
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AssumeRoleWithWebIdentityOperationRequest](src/AmazonIam/Requests/Operations/AssumeRoleWithWebIdentityOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[AssumeRoleWithWebIdentityError](src/AmazonIam/Errors/AssumeRoleWithWebIdentityError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, AssumeRoleWithWebIdentityError&gt;&gt; AssumeRoleWithWebIdentityAsResult(AssumeRoleWithWebIdentityOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task AssumeRoot(AssumeRootOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a set of short term credentials you can use to perform privileged tasks on a member account in your organization. You must use credentials from an Organizations management account or a delegated administrator account for IAM to call AssumeRoot. You cannot use root user credentials to make this call. Before you can launch a privileged session, you must have centralized root access in your organization. For steps to enable this feature, see Centralize root access for member accounts in the IAM User Guide. The STS global endpoint is not supported for AssumeRoot. You must send this request to a Regional STS endpoint. For more information, see Endpoints. You can track AssumeRoot in CloudTrail logs to determine what actions were performed in a session. For more information, see Track privileged tasks in CloudTrail in the IAM User Guide. When granting access to privileged tasks you should only grant the necessary permissions required to perform that task. For more information, see Security best practices in IAM. In addition, you can use service control policies (SCPs) to manage and limit permissions in your organization. See General examples in the Organizations User Guide for mor

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.AssumeRoot(new AssumeRootOperationRequest
    {
        Body = new ActionAssumeRootRequest
        {
            TargetPrincipal = "some example string",
            TaskPolicyArn = new PolicyDescriptorType(),
        },
    });
}
catch (ApiException<AssumeRootError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.AssumeRootAsResult(new AssumeRootOperationRequest
{
    Body = new ActionAssumeRootRequest
    {
        TargetPrincipal = "some example string",
        TaskPolicyArn = new PolicyDescriptorType(),
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AssumeRootOperationRequest](src/AmazonIam/Requests/Operations/AssumeRootOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[AssumeRootError](src/AmazonIam/Errors/AssumeRootError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, AssumeRootError&gt;&gt; AssumeRootAsResult(AssumeRootOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ChangePassword(ChangePasswordOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Changes the password of the IAM user who is calling this operation. This operation can be performed using the CLI, the Amazon Web Services API, or the My Security Credentials page in the Amazon Web Services Management Console. The Amazon Web Services account root user password is not affected by this operation. Use UpdateLoginProfile to use the CLI, the Amazon Web Services API, or the Users page in the IAM console to change the password for any IAM user. For more information about modifying passwords, see Managing passwords in the IAM User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ChangePassword(new ChangePasswordOperationRequest
    {
        Body = new ActionChangePasswordRequest
        {
            OldPassword = "some example string",
            NewPassword = "some example string",
        },
    });
}
catch (ApiException<ChangePasswordError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ChangePasswordAsResult(new ChangePasswordOperationRequest
{
    Body = new ActionChangePasswordRequest { OldPassword = "some example string", NewPassword = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ChangePasswordOperationRequest](src/AmazonIam/Requests/Operations/ChangePasswordOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[ChangePasswordError](src/AmazonIam/Errors/ChangePasswordError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ChangePasswordError&gt;&gt; ChangePasswordAsResult(ChangePasswordOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateAccountAlias(CreateAccountAliasOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an alias for your Amazon Web Services account. For information about using an Amazon Web Services account alias, see Creating, deleting, and listing an Amazon Web Services account alias in the Amazon Web Services Sign-In User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.CreateAccountAlias(new CreateAccountAliasOperationRequest
    {
        Body = new ActionCreateAccountAliasRequest { AccountAlias = "some example string" },
    });
}
catch (ApiException<CreateAccountAliasError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.CreateAccountAliasAsResult(new CreateAccountAliasOperationRequest
{
    Body = new ActionCreateAccountAliasRequest { AccountAlias = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateAccountAliasOperationRequest](src/AmazonIam/Requests/Operations/CreateAccountAliasOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[CreateAccountAliasError](src/AmazonIam/Errors/CreateAccountAliasError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateAccountAliasError&gt;&gt; CreateAccountAliasAsResult(CreateAccountAliasOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ProfileDetailResponse&gt; CreateProfile(CreateProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a profile, a list of the roles that Roles Anywhere service is trusted to assume. You use profiles to intersect permissions with IAM managed policies. Required permissions: rolesanywhere:CreateProfile.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.CreateProfile(new CreateProfileRequest());
    // TODO: Handle 'response' of type ProfileDetailResponse
}
catch (ApiException<CreateProfileError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.CreateProfileAsResult(new CreateProfileRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ProfileDetailResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateProfileRequest](src/AmazonIam/Requests/Operations/CreateProfileRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ProfileDetailResponse](src/AmazonIam/Models/ProfileDetailResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[CreateProfileError](src/AmazonIam/Errors/CreateProfileError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ProfileDetailResponse, CreateProfileError&gt;&gt; CreateProfileAsResult(CreateProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateServiceLinkedRole(CreateServiceLinkedRoleOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an IAM role that is linked to a specific Amazon Web Services service. The service controls the attached policies and when the role can be deleted. This helps ensure that the service is not broken by an unexpectedly changed or deleted role, which could put your Amazon Web Services resources into an unknown state. Allowing the service to control the role helps improve service stability and proper cleanup when a service and its role are no longer needed. For more information, see Using service-linked roles in the IAM User Guide. To attach a policy to this service-linked role, you must make the request using the Amazon Web Services service that depends on this role.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.CreateServiceLinkedRole(new CreateServiceLinkedRoleOperationRequest
    {
        Body = new ActionCreateServiceLinkedRoleRequest { AwsServiceName = "some example string" },
    });
}
catch (ApiException<CreateServiceLinkedRoleError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.CreateServiceLinkedRoleAsResult(new CreateServiceLinkedRoleOperationRequest
{
    Body = new ActionCreateServiceLinkedRoleRequest { AwsServiceName = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateServiceLinkedRoleOperationRequest](src/AmazonIam/Requests/Operations/CreateServiceLinkedRoleOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[CreateServiceLinkedRoleError](src/AmazonIam/Errors/CreateServiceLinkedRoleError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateServiceLinkedRoleError&gt;&gt; CreateServiceLinkedRoleAsResult(CreateServiceLinkedRoleOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;TrustAnchorDetailResponse&gt; CreateTrustAnchor(CreateTrustAnchorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a trust anchor to establish trust between IAM Roles Anywhere and your certificate authority (CA). You can define a trust anchor as a reference to an Private Certificate Authority (Private CA) or by uploading a CA certificate. Your Amazon Web Services workloads can authenticate with the trust anchor using certificates issued by the CA in exchange for temporary Amazon Web Services credentials. Required permissions: rolesanywhere:CreateTrustAnchor.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.CreateTrustAnchor(new CreateTrustAnchorRequest());
    // TODO: Handle 'response' of type TrustAnchorDetailResponse
}
catch (ApiException<CreateTrustAnchorError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.CreateTrustAnchorAsResult(new CreateTrustAnchorRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type TrustAnchorDetailResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateTrustAnchorRequest](src/AmazonIam/Requests/Operations/CreateTrustAnchorRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[TrustAnchorDetailResponse](src/AmazonIam/Models/TrustAnchorDetailResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[CreateTrustAnchorError](src/AmazonIam/Errors/CreateTrustAnchorError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;TrustAnchorDetailResponse, CreateTrustAnchorError&gt;&gt; CreateTrustAnchorAsResult(CreateTrustAnchorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeactivateMfaDevice(DeactivateMfaDeviceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deactivates the specified MFA device and removes it from association with the user name for which it was originally enabled. For more information about creating and working with virtual MFA devices, see Enabling a virtual multi-factor authentication (MFA) device in the IAM User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DeactivateMfaDevice(new DeactivateMfaDeviceOperationRequest
    {
        Body = new ActionDeactivateMfaDeviceRequest { SerialNumber = "some example string" },
    });
}
catch (ApiException<DeactivateMfaDeviceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DeactivateMfaDeviceAsResult(new DeactivateMfaDeviceOperationRequest
{
    Body = new ActionDeactivateMfaDeviceRequest { SerialNumber = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeactivateMfaDeviceOperationRequest](src/AmazonIam/Requests/Operations/DeactivateMfaDeviceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[DeactivateMfaDeviceError](src/AmazonIam/Errors/DeactivateMfaDeviceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeactivateMfaDeviceError&gt;&gt; DeactivateMfaDeviceAsResult(DeactivateMfaDeviceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DecodeAuthorizationMessage(DecodeAuthorizationMessageOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Decodes additional information about the authorization status of a request from an encoded message returned in response to an Amazon Web Services request. For example, if a user is not authorized to perform an operation that he or she has requested, the request returns a Client.UnauthorizedOperation response (an HTTP 403 response). Some Amazon Web Services operations additionally return an encoded message that can provide details about this authorization failure. Only certain Amazon Web Services operations return an encoded authorization message. The documentation for an individual operation indicates whether that operation returns an encoded message in addition to returning an HTTP code. The message is encoded because the details of the authorization status can contain privileged information that the user who requested the operation should not see. To decode an authorization status message, a user must be granted permissions through an IAM policy to request the DecodeAuthorizationMessage (sts:DecodeAuthorizationMessage) action. The decoded message includes the following type of information: Whether the request was denied due to an explicit deny or due to the absence of an explicit

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DecodeAuthorizationMessage(new DecodeAuthorizationMessageOperationRequest
    {
        Body = new ActionDecodeAuthorizationMessageRequest { EncodedMessage = "some example string" },
    });
}
catch (ApiException<DecodeAuthorizationMessageError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DecodeAuthorizationMessageAsResult(new DecodeAuthorizationMessageOperationRequest
{
    Body = new ActionDecodeAuthorizationMessageRequest { EncodedMessage = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DecodeAuthorizationMessageOperationRequest](src/AmazonIam/Requests/Operations/DecodeAuthorizationMessageOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[DecodeAuthorizationMessageError](src/AmazonIam/Errors/DecodeAuthorizationMessageError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DecodeAuthorizationMessageError&gt;&gt; DecodeAuthorizationMessageAsResult(DecodeAuthorizationMessageOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteAccountAlias(DeleteAccountAliasOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified Amazon Web Services account alias. For information about using an Amazon Web Services account alias, see Creating, deleting, and listing an Amazon Web Services account alias in the Amazon Web Services Sign-In User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DeleteAccountAlias(new DeleteAccountAliasOperationRequest
    {
        Body = new ActionDeleteAccountAliasRequest { AccountAlias = "some example string" },
    });
}
catch (ApiException<DeleteAccountAliasError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DeleteAccountAliasAsResult(new DeleteAccountAliasOperationRequest
{
    Body = new ActionDeleteAccountAliasRequest { AccountAlias = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAccountAliasOperationRequest](src/AmazonIam/Requests/Operations/DeleteAccountAliasOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[DeleteAccountAliasError](src/AmazonIam/Errors/DeleteAccountAliasError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteAccountAliasError&gt;&gt; DeleteAccountAliasAsResult(DeleteAccountAliasOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteAttributeMappingResponse&gt; DeleteAttributeMapping(DeleteAttributeMappingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete an entry from the attribute mapping rules enforced by a given profile.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.DeleteAttributeMapping(new DeleteAttributeMappingRequest
    {
        ProfileId = "some example string",
        CertificateField = "some example string",
    });
    // TODO: Handle 'response' of type DeleteAttributeMappingResponse
}
catch (ApiException<DeleteAttributeMappingError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DeleteAttributeMappingAsResult(new DeleteAttributeMappingRequest
{
    ProfileId = "some example string",
    CertificateField = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DeleteAttributeMappingResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAttributeMappingRequest](src/AmazonIam/Requests/Operations/DeleteAttributeMappingRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteAttributeMappingResponse](src/AmazonIam/Models/DeleteAttributeMappingResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[DeleteAttributeMappingError](src/AmazonIam/Errors/DeleteAttributeMappingError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DeleteAttributeMappingResponse, DeleteAttributeMappingError&gt;&gt; DeleteAttributeMappingAsResult(DeleteAttributeMappingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteRolePermissionsBoundary(DeleteRolePermissionsBoundaryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the permissions boundary for the specified IAM role. You cannot set the boundary for a service-linked role. Deleting the permissions boundary for a role might increase its permissions. For example, it might allow anyone who assumes the role to perform all the actions granted in its permissions policies.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DeleteRolePermissionsBoundary(new DeleteRolePermissionsBoundaryOperationRequest
    {
        Body = new ActionDeleteRolePermissionsBoundaryRequest { RoleName = "some example string" },
    });
}
catch (ApiException<DeleteRolePermissionsBoundaryError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DeleteRolePermissionsBoundaryAsResult(
    new DeleteRolePermissionsBoundaryOperationRequest
    {
        Body = new ActionDeleteRolePermissionsBoundaryRequest { RoleName = "some example string" },
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteRolePermissionsBoundaryOperationRequest](src/AmazonIam/Requests/Operations/DeleteRolePermissionsBoundaryOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[DeleteRolePermissionsBoundaryError](src/AmazonIam/Errors/DeleteRolePermissionsBoundaryError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteRolePermissionsBoundaryError&gt;&gt; DeleteRolePermissionsBoundaryAsResult(DeleteRolePermissionsBoundaryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteServiceLinkedRole(DeleteServiceLinkedRoleOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Submits a service-linked role deletion request and returns a DeletionTaskId, which you can use to check the status of the deletion. Before you call this operation, confirm that the role has no active sessions and that any resources used by the role in the linked service are deleted. If you call this operation more than once for the same service-linked role and an earlier deletion task is not complete, then the DeletionTaskId of the earlier request is returned. If you submit a deletion request for a service-linked role whose linked service is still accessing a resource, then the deletion task fails. If it fails, the GetServiceLinkedRoleDeletionStatus operation returns the reason for the failure, usually including the resources that must be deleted. To delete the service-linked role, you must first remove those resources from the linked service and then submit the deletion request again. Resources are specific to the service that is linked to the role. For more information about removing resources from a service, see the Amazon Web Services documentation for your service. For more information about service-linked roles, see Roles terms and concepts: Amazon Web Services service-linked

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DeleteServiceLinkedRole(new DeleteServiceLinkedRoleOperationRequest
    {
        Body = new ActionDeleteServiceLinkedRoleRequest { RoleName = "some example string" },
    });
}
catch (ApiException<DeleteServiceLinkedRoleError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DeleteServiceLinkedRoleAsResult(new DeleteServiceLinkedRoleOperationRequest
{
    Body = new ActionDeleteServiceLinkedRoleRequest { RoleName = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteServiceLinkedRoleOperationRequest](src/AmazonIam/Requests/Operations/DeleteServiceLinkedRoleOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[DeleteServiceLinkedRoleError](src/AmazonIam/Errors/DeleteServiceLinkedRoleError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteServiceLinkedRoleError&gt;&gt; DeleteServiceLinkedRoleAsResult(DeleteServiceLinkedRoleOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteUserPermissionsBoundary(DeleteUserPermissionsBoundaryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the permissions boundary for the specified IAM user. Deleting the permissions boundary for a user might increase its permissions by allowing the user to perform all the actions granted in its permissions policies.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DeleteUserPermissionsBoundary(new DeleteUserPermissionsBoundaryOperationRequest
    {
        Body = new ActionDeleteUserPermissionsBoundaryRequest { UserName = "some example string" },
    });
}
catch (ApiException<DeleteUserPermissionsBoundaryError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DeleteUserPermissionsBoundaryAsResult(
    new DeleteUserPermissionsBoundaryOperationRequest
    {
        Body = new ActionDeleteUserPermissionsBoundaryRequest { UserName = "some example string" },
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteUserPermissionsBoundaryOperationRequest](src/AmazonIam/Requests/Operations/DeleteUserPermissionsBoundaryOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[DeleteUserPermissionsBoundaryError](src/AmazonIam/Errors/DeleteUserPermissionsBoundaryError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteUserPermissionsBoundaryError&gt;&gt; DeleteUserPermissionsBoundaryAsResult(DeleteUserPermissionsBoundaryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DisableOrganizationsRootCredentialsManagement(DisableOrganizationsRootCredentialsManagementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disables the management of privileged root user credentials across member accounts in your organization. When you disable this feature, the management account and the delegated administrator for IAM can no longer manage root user credentials for member accounts in your organization.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DisableOrganizationsRootCredentialsManagement(
        new DisableOrganizationsRootCredentialsManagementRequest
        {
            Body = new ActionDisableOrganizationsRootCredentialsManagementRequest(),
        });
}
catch (ApiException<DisableOrganizationsRootCredentialsManagementError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DisableOrganizationsRootCredentialsManagementAsResult(
    new DisableOrganizationsRootCredentialsManagementRequest
    {
        Body = new ActionDisableOrganizationsRootCredentialsManagementRequest(),
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DisableOrganizationsRootCredentialsManagementRequest](src/AmazonIam/Requests/Operations/DisableOrganizationsRootCredentialsManagementRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[DisableOrganizationsRootCredentialsManagementError](src/AmazonIam/Errors/DisableOrganizationsRootCredentialsManagementError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DisableOrganizationsRootCredentialsManagementError&gt;&gt; DisableOrganizationsRootCredentialsManagementAsResult(DisableOrganizationsRootCredentialsManagementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DisableOrganizationsRootSessions(DisableOrganizationsRootSessionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disables root user sessions for privileged tasks across member accounts in your organization. When you disable this feature, the management account and the delegated administrator for IAM can no longer perform privileged tasks on member accounts in your organization.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DisableOrganizationsRootSessions(new DisableOrganizationsRootSessionsRequest
    {
        Body = new ActionDisableOrganizationsRootSessionsRequest(),
    });
}
catch (ApiException<DisableOrganizationsRootSessionsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DisableOrganizationsRootSessionsAsResult(
    new DisableOrganizationsRootSessionsRequest { Body = new ActionDisableOrganizationsRootSessionsRequest() });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DisableOrganizationsRootSessionsRequest](src/AmazonIam/Requests/Operations/DisableOrganizationsRootSessionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[DisableOrganizationsRootSessionsError](src/AmazonIam/Errors/DisableOrganizationsRootSessionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DisableOrganizationsRootSessionsError&gt;&gt; DisableOrganizationsRootSessionsAsResult(DisableOrganizationsRootSessionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DisableOutboundWebIdentityFederation(DisableOutboundWebIdentityFederationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disables the outbound identity federation feature for your Amazon Web Services account. When disabled, IAM principals in the account cannot use the GetWebIdentityToken API to obtain JSON Web Tokens (JWTs) for authentication with external services. This operation does not affect tokens that were issued before the feature was disabled.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DisableOutboundWebIdentityFederation(new DisableOutboundWebIdentityFederationRequest
    {
        Body = new ActionDisableOutboundWebIdentityFederationRequest(),
    });
}
catch (ApiException<DisableOutboundWebIdentityFederationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DisableOutboundWebIdentityFederationAsResult(
    new DisableOutboundWebIdentityFederationRequest { Body = new ActionDisableOutboundWebIdentityFederationRequest() });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DisableOutboundWebIdentityFederationRequest](src/AmazonIam/Requests/Operations/DisableOutboundWebIdentityFederationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[DisableOutboundWebIdentityFederationError](src/AmazonIam/Errors/DisableOutboundWebIdentityFederationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DisableOutboundWebIdentityFederationError&gt;&gt; DisableOutboundWebIdentityFederationAsResult(DisableOutboundWebIdentityFederationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task EnableOrganizationsRootCredentialsManagement(EnableOrganizationsRootCredentialsManagementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Enables the management of privileged root user credentials across member accounts in your organization. When you enable root credentials management for centralized root access, the management account and the delegated administrator for IAM can manage root user credentials for member accounts in your organization. Before you enable centralized root access, you must have an account configured with the following settings: You must manage your Amazon Web Services accounts in Organizations. Enable trusted access for Identity and Access Management in Organizations. For details, see IAM and Organizations in the Organizations User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.EnableOrganizationsRootCredentialsManagement(
        new EnableOrganizationsRootCredentialsManagementRequest
        {
            Body = new ActionEnableOrganizationsRootCredentialsManagementRequest(),
        });
}
catch (ApiException<EnableOrganizationsRootCredentialsManagementError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.EnableOrganizationsRootCredentialsManagementAsResult(
    new EnableOrganizationsRootCredentialsManagementRequest
    {
        Body = new ActionEnableOrganizationsRootCredentialsManagementRequest(),
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[EnableOrganizationsRootCredentialsManagementRequest](src/AmazonIam/Requests/Operations/EnableOrganizationsRootCredentialsManagementRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[EnableOrganizationsRootCredentialsManagementError](src/AmazonIam/Errors/EnableOrganizationsRootCredentialsManagementError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, EnableOrganizationsRootCredentialsManagementError&gt;&gt; EnableOrganizationsRootCredentialsManagementAsResult(EnableOrganizationsRootCredentialsManagementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task EnableOrganizationsRootSessions(EnableOrganizationsRootSessionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Allows the management account or delegated administrator to perform privileged tasks on member accounts in your organization. For more information, see Centrally manage root access for member accounts in the Identity and Access Management User Guide. Before you enable this feature, you must have an account configured with the following settings: You must manage your Amazon Web Services accounts in Organizations. Enable trusted access for Identity and Access Management in Organizations. For details, see IAM and Organizations in the Organizations User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.EnableOrganizationsRootSessions(new EnableOrganizationsRootSessionsRequest
    {
        Body = new ActionEnableOrganizationsRootSessionsRequest(),
    });
}
catch (ApiException<EnableOrganizationsRootSessionsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.EnableOrganizationsRootSessionsAsResult(new EnableOrganizationsRootSessionsRequest
{
    Body = new ActionEnableOrganizationsRootSessionsRequest(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[EnableOrganizationsRootSessionsRequest](src/AmazonIam/Requests/Operations/EnableOrganizationsRootSessionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[EnableOrganizationsRootSessionsError](src/AmazonIam/Errors/EnableOrganizationsRootSessionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, EnableOrganizationsRootSessionsError&gt;&gt; EnableOrganizationsRootSessionsAsResult(EnableOrganizationsRootSessionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task EnableOutboundWebIdentityFederation(EnableOutboundWebIdentityFederationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Enables the outbound identity federation feature for your Amazon Web Services account. When enabled, IAM principals in your account can use the GetWebIdentityToken API to obtain JSON Web Tokens (JWTs) for secure authentication with external services. This operation also generates a unique issuer URL for your Amazon Web Services account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.EnableOutboundWebIdentityFederation(new EnableOutboundWebIdentityFederationRequest
    {
        Body = new ActionEnableOutboundWebIdentityFederationRequest(),
    });
}
catch (ApiException<EnableOutboundWebIdentityFederationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.EnableOutboundWebIdentityFederationAsResult(
    new EnableOutboundWebIdentityFederationRequest { Body = new ActionEnableOutboundWebIdentityFederationRequest() });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[EnableOutboundWebIdentityFederationRequest](src/AmazonIam/Requests/Operations/EnableOutboundWebIdentityFederationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[EnableOutboundWebIdentityFederationError](src/AmazonIam/Errors/EnableOutboundWebIdentityFederationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, EnableOutboundWebIdentityFederationError&gt;&gt; EnableOutboundWebIdentityFederationAsResult(EnableOutboundWebIdentityFederationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GenerateCredentialReport(GenerateCredentialReportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Generates a credential report for the Amazon Web Services account. For more information about the credential report, see Getting credential reports in the IAM User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GenerateCredentialReport(new GenerateCredentialReportRequest
    {
        Body = new ActionGenerateCredentialReportRequest(),
    });
}
catch (ApiException<GenerateCredentialReportError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GenerateCredentialReportAsResult(new GenerateCredentialReportRequest
{
    Body = new ActionGenerateCredentialReportRequest(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GenerateCredentialReportRequest](src/AmazonIam/Requests/Operations/GenerateCredentialReportRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[GenerateCredentialReportError](src/AmazonIam/Errors/GenerateCredentialReportError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GenerateCredentialReportError&gt;&gt; GenerateCredentialReportAsResult(GenerateCredentialReportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GenerateOrganizationsAccessReport(GenerateOrganizationsAccessReportOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Generates a report for service last accessed data for Organizations. You can generate a report for any entities (organization root, organizational unit, or account) or policies in your organization. To call this operation, you must be signed in using your Organizations management account credentials. You can use your long-term IAM user or root user credentials, or temporary credentials from assuming an IAM role. SCPs must be enabled for your organization root. You must have the required IAM and Organizations permissions. For more information, see Refining permissions using service last accessed data in the IAM User Guide. You can generate a service last accessed data report for entities by specifying only the entity's path. This data includes a list of services that are allowed by any service control policies (SCPs) that apply to the entity. You can generate a service last accessed data report for a policy by specifying an entity's path and an optional Organizations policy ID. This data includes a list of services that are allowed by the specified SCP. For each service in both report types, the data includes the most recent account activity that the policy allows to account princip

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GenerateOrganizationsAccessReport(new GenerateOrganizationsAccessReportOperationRequest
    {
        Body = new ActionGenerateOrganizationsAccessReportRequest { EntityPath = "some example string" },
    });
}
catch (ApiException<GenerateOrganizationsAccessReportError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GenerateOrganizationsAccessReportAsResult(
    new GenerateOrganizationsAccessReportOperationRequest
    {
        Body = new ActionGenerateOrganizationsAccessReportRequest { EntityPath = "some example string" },
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GenerateOrganizationsAccessReportOperationRequest](src/AmazonIam/Requests/Operations/GenerateOrganizationsAccessReportOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[GenerateOrganizationsAccessReportError](src/AmazonIam/Errors/GenerateOrganizationsAccessReportError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GenerateOrganizationsAccessReportError&gt;&gt; GenerateOrganizationsAccessReportAsResult(GenerateOrganizationsAccessReportOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetAccessKeyInfo(GetAccessKeyInfoOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the account identifier for the specified access key ID. Access keys consist of two parts: an access key ID (for example, AKIAIOSFODNN7EXAMPLE) and a secret access key (for example, wJalrXUtnFEMI/K7MDENG/bPxRfiCYEXAMPLEKEY). For more information about access keys, see Managing Access Keys for IAM Users in the IAM User Guide. When you pass an access key ID to this operation, it returns the ID of the Amazon Web Services account to which the keys belong. Access key IDs beginning with AKIA are long-term credentials for an IAM user or the Amazon Web Services account root user. Access key IDs beginning with ASIA are temporary credentials that are created using STS operations. If the account in the response belongs to you, you can sign in as the root user and review your root user access keys. Then, you can pull a credentials report to learn which IAM user owns the keys. To learn who requested the temporary credentials for an ASIA access key, view the STS events in your CloudTrail logs in the IAM User Guide. This operation does not indicate the state of the access key. The key might be active, inactive, or deleted. Active keys might not have permissions to perform an operation. Pro

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetAccessKeyInfo(new GetAccessKeyInfoOperationRequest
    {
        Body = new ActionGetAccessKeyInfoRequest { AccessKeyId = "some example string" },
    });
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetAccessKeyInfoAsResult(new GetAccessKeyInfoOperationRequest
{
    Body = new ActionGetAccessKeyInfoRequest { AccessKeyId = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAccessKeyInfoOperationRequest](src/AmazonIam/Requests/Operations/GetAccessKeyInfoOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonIam/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, RawError&gt;&gt; GetAccessKeyInfoAsResult(GetAccessKeyInfoOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetAccessKeyLastUsed(GetAccessKeyLastUsedOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about when the specified access key was last used. The information includes the date and time of last use, along with the Amazon Web Services service and Region that were specified in the last request made with that key.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetAccessKeyLastUsed(new GetAccessKeyLastUsedOperationRequest
    {
        Body = new ActionGetAccessKeyLastUsedRequest { AccessKeyId = "some example string" },
    });
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetAccessKeyLastUsedAsResult(new GetAccessKeyLastUsedOperationRequest
{
    Body = new ActionGetAccessKeyLastUsedRequest { AccessKeyId = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAccessKeyLastUsedOperationRequest](src/AmazonIam/Requests/Operations/GetAccessKeyLastUsedOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonIam/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, RawError&gt;&gt; GetAccessKeyLastUsedAsResult(GetAccessKeyLastUsedOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetAccountAuthorizationDetails(GetAccountAuthorizationDetailsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about all IAM users, groups, roles, and policies in your Amazon Web Services account, including their relationships to one another. Use this operation to obtain a snapshot of the configuration of IAM permissions (users, groups, roles, and policies) in your account. Policies returned by this operation are URL-encoded compliant with RFC 3986. You can use a URL decoding method to convert the policy back to plain JSON text. For example, if you use Java, you can use the decode method of the java.net.URLDecoder utility class in the Java SDK. Other languages and SDKs provide similar functionality, and some SDKs do this decoding automatically. You can optionally filter the results using the Filter parameter. You can paginate the results using the MaxItems and Marker parameters.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetAccountAuthorizationDetails(new GetAccountAuthorizationDetailsOperationRequest
    {
        Body = new ActionGetAccountAuthorizationDetailsRequest(),
    });
}
catch (ApiException<GetAccountAuthorizationDetailsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetAccountAuthorizationDetailsAsResult(
    new GetAccountAuthorizationDetailsOperationRequest { Body = new ActionGetAccountAuthorizationDetailsRequest() });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAccountAuthorizationDetailsOperationRequest](src/AmazonIam/Requests/Operations/GetAccountAuthorizationDetailsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[GetAccountAuthorizationDetailsError](src/AmazonIam/Errors/GetAccountAuthorizationDetailsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetAccountAuthorizationDetailsError&gt;&gt; GetAccountAuthorizationDetailsAsResult(GetAccountAuthorizationDetailsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetAccountProperties(GetAccountPropertiesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the account-level properties for the caller's Amazon Web Services account. Account properties are configuration settings that control account-wide IAM features such as Role Manager. The service returns properties as key-value pairs in Namespace/PropertyName format. Each namespace groups related configuration settings. Use PutAccountProperties to modify these properties.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetAccountProperties(new GetAccountPropertiesRequest
    {
        Body = new ActionGetAccountPropertiesRequest(),
    });
}
catch (ApiException<GetAccountPropertiesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetAccountPropertiesAsResult(new GetAccountPropertiesRequest
{
    Body = new ActionGetAccountPropertiesRequest(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAccountPropertiesRequest](src/AmazonIam/Requests/Operations/GetAccountPropertiesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[GetAccountPropertiesError](src/AmazonIam/Errors/GetAccountPropertiesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetAccountPropertiesError&gt;&gt; GetAccountPropertiesAsResult(GetAccountPropertiesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetAccountSummary(GetAccountSummaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about IAM entity usage and IAM quotas in the Amazon Web Services account. For information about IAM quotas, see IAM and STS quotas in the IAM User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetAccountSummary(new GetAccountSummaryRequest
    {
        Body = new ActionGetAccountSummaryRequest(),
    });
}
catch (ApiException<GetAccountSummaryError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetAccountSummaryAsResult(new GetAccountSummaryRequest
{
    Body = new ActionGetAccountSummaryRequest(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAccountSummaryRequest](src/AmazonIam/Requests/Operations/GetAccountSummaryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[GetAccountSummaryError](src/AmazonIam/Errors/GetAccountSummaryError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetAccountSummaryError&gt;&gt; GetAccountSummaryAsResult(GetAccountSummaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetCallerIdentity(GetCallerIdentityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns details about the IAM user or role whose credentials are used to call the operation. No permissions are required to perform this operation. If an administrator attaches a policy to your identity that explicitly denies access to the sts:GetCallerIdentity action, you can still perform this operation. Permissions are not required because the same information is returned when access is denied. To view an example response, see I Am Not Authorized to Perform: iam:DeleteVirtualMFADevice in the IAM User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetCallerIdentity(new GetCallerIdentityRequest
    {
        Body = new ActionGetCallerIdentityRequest(),
    });
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetCallerIdentityAsResult(new GetCallerIdentityRequest
{
    Body = new ActionGetCallerIdentityRequest(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCallerIdentityRequest](src/AmazonIam/Requests/Operations/GetCallerIdentityRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonIam/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, RawError&gt;&gt; GetCallerIdentityAsResult(GetCallerIdentityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetContextKeysForCustomPolicy(GetContextKeysForCustomPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets a list of all of the context keys referenced in the input policies. The policies are supplied as a list of one or more strings. To get the context keys from policies associated with an IAM user, group, or role, use GetContextKeysForPrincipalPolicy. Context keys are variables maintained by Amazon Web Services and its services that provide details about the context of an API query request. Context keys can be evaluated by testing against a value specified in an IAM policy. Use GetContextKeysForCustomPolicy to understand what key names and values you must supply when you call SimulateCustomPolicy. Note that all parameters are shown in unencoded form here for clarity but must be URL encoded to be included as a part of a real HTML request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetContextKeysForCustomPolicy(new GetContextKeysForCustomPolicyOperationRequest
    {
        Body = new ActionGetContextKeysForCustomPolicyRequest { PolicyInputList = ["some example string"] },
    });
}
catch (ApiException<GetContextKeysForCustomPolicyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetContextKeysForCustomPolicyAsResult(
    new GetContextKeysForCustomPolicyOperationRequest
    {
        Body = new ActionGetContextKeysForCustomPolicyRequest { PolicyInputList = ["some example string"] },
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetContextKeysForCustomPolicyOperationRequest](src/AmazonIam/Requests/Operations/GetContextKeysForCustomPolicyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[GetContextKeysForCustomPolicyError](src/AmazonIam/Errors/GetContextKeysForCustomPolicyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetContextKeysForCustomPolicyError&gt;&gt; GetContextKeysForCustomPolicyAsResult(GetContextKeysForCustomPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetContextKeysForPrincipalPolicy(GetContextKeysForPrincipalPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets a list of all of the context keys referenced in all the IAM policies that are attached to the specified IAM entity. The entity can be an IAM user, group, or role. If you specify a user, then the request also includes all of the policies attached to groups that the user is a member of. You can optionally include a list of one or more additional policies, specified as strings. If you want to include only a list of policies by string, use GetContextKeysForCustomPolicy instead. Note: This operation discloses information about the permissions granted to other users. If you do not want users to see other user's permissions, then consider allowing them to use GetContextKeysForCustomPolicy instead. Context keys are variables maintained by Amazon Web Services and its services that provide details about the context of an API query request. Context keys can be evaluated by testing against a value in an IAM policy. Use GetContextKeysForPrincipalPolicy to understand what key names and values you must supply when you call SimulatePrincipalPolicy. This operation doesn't return context keys referenced by service control policies (SCPs). Only context keys referenced by the identity-based polic

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetContextKeysForPrincipalPolicy(new GetContextKeysForPrincipalPolicyOperationRequest
    {
        Body = new ActionGetContextKeysForPrincipalPolicyRequest { PolicySourceArn = "some example string" },
    });
}
catch (ApiException<GetContextKeysForPrincipalPolicyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetContextKeysForPrincipalPolicyAsResult(
    new GetContextKeysForPrincipalPolicyOperationRequest
    {
        Body = new ActionGetContextKeysForPrincipalPolicyRequest { PolicySourceArn = "some example string" },
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetContextKeysForPrincipalPolicyOperationRequest](src/AmazonIam/Requests/Operations/GetContextKeysForPrincipalPolicyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[GetContextKeysForPrincipalPolicyError](src/AmazonIam/Errors/GetContextKeysForPrincipalPolicyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetContextKeysForPrincipalPolicyError&gt;&gt; GetContextKeysForPrincipalPolicyAsResult(GetContextKeysForPrincipalPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetCredentialReport(GetCredentialReportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a credential report for the Amazon Web Services account. For more information about the credential report, see Getting credential reports in the IAM User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetCredentialReport(new GetCredentialReportRequest
    {
        Body = new ActionGetCredentialReportRequest(),
    });
}
catch (ApiException<GetCredentialReportError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetCredentialReportAsResult(new GetCredentialReportRequest
{
    Body = new ActionGetCredentialReportRequest(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCredentialReportRequest](src/AmazonIam/Requests/Operations/GetCredentialReportRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[GetCredentialReportError](src/AmazonIam/Errors/GetCredentialReportError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetCredentialReportError&gt;&gt; GetCredentialReportAsResult(GetCredentialReportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetDelegatedAccessToken(GetDelegatedAccessTokenOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Exchanges a trade-in token for temporary Amazon Web Services credentials with the permissions associated with the assumed principal. This operation allows you to obtain credentials for a specific principal based on a trade-in token, enabling delegation of access to Amazon Web Services resources.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetDelegatedAccessToken(new GetDelegatedAccessTokenOperationRequest
    {
        Body = new ActionGetDelegatedAccessTokenRequest { TradeInToken = "some example string" },
    });
}
catch (ApiException<GetDelegatedAccessTokenError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetDelegatedAccessTokenAsResult(new GetDelegatedAccessTokenOperationRequest
{
    Body = new ActionGetDelegatedAccessTokenRequest { TradeInToken = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetDelegatedAccessTokenOperationRequest](src/AmazonIam/Requests/Operations/GetDelegatedAccessTokenOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[GetDelegatedAccessTokenError](src/AmazonIam/Errors/GetDelegatedAccessTokenError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetDelegatedAccessTokenError&gt;&gt; GetDelegatedAccessTokenAsResult(GetDelegatedAccessTokenOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetFederationToken(GetFederationTokenOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a set of temporary security credentials (consisting of an access key ID, a secret access key, and a security token) for a user. A typical use is in a proxy application that gets temporary security credentials on behalf of distributed applications inside a corporate network. You must call the GetFederationToken operation using the long-term security credentials of an IAM user. As a result, this call is appropriate in contexts where those credentials can be safeguarded, usually in a server-based application. For a comparison of GetFederationToken with the other API operations that produce temporary credentials, see Requesting Temporary Security Credentials and Compare STS credentials in the IAM User Guide. Although it is possible to call GetFederationToken using the security credentials of an Amazon Web Services account root user rather than an IAM user that you create for the purpose of a proxy application, we do not recommend it. For more information, see Safeguard your root user credentials and don't use them for everyday tasks in the IAM User Guide. You can create a mobile-based or browser-based app that can authenticate users using a web identity provider like Login with

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetFederationToken(new GetFederationTokenOperationRequest
    {
        Body = new ActionGetFederationTokenRequest { Name = "some example string" },
    });
}
catch (ApiException<GetFederationTokenError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetFederationTokenAsResult(new GetFederationTokenOperationRequest
{
    Body = new ActionGetFederationTokenRequest { Name = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetFederationTokenOperationRequest](src/AmazonIam/Requests/Operations/GetFederationTokenOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[GetFederationTokenError](src/AmazonIam/Errors/GetFederationTokenError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetFederationTokenError&gt;&gt; GetFederationTokenAsResult(GetFederationTokenOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetHumanReadableSummary(GetHumanReadableSummaryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a human readable summary for a given entity. At this time, the only supported entity type is delegation-request This method uses a Large Language Model (LLM) to generate the summary. If a delegation request has no owner or owner account, GetHumanReadableSummary for that delegation request can be called by any account. If the owner account is assigned but there is no owner id, only identities within that owner account can call GetHumanReadableSummary for the delegation request to retrieve a summary of that request. Once the delegation request is fully owned, the owner of the request gets a default permission to get that delegation request. For more details, read default permissions granted to delegation requests. These rules are identical to GetDelegationRequest API behavior, such that a party who has permissions to call GetDelegationRequest for a given delegation request will always be able to retrieve the human readable summary for that request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetHumanReadableSummary(new GetHumanReadableSummaryOperationRequest
    {
        Body = new ActionGetHumanReadableSummaryRequest { EntityArn = "some example string" },
    });
}
catch (ApiException<GetHumanReadableSummaryError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetHumanReadableSummaryAsResult(new GetHumanReadableSummaryOperationRequest
{
    Body = new ActionGetHumanReadableSummaryRequest { EntityArn = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHumanReadableSummaryOperationRequest](src/AmazonIam/Requests/Operations/GetHumanReadableSummaryOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[GetHumanReadableSummaryError](src/AmazonIam/Errors/GetHumanReadableSummaryError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetHumanReadableSummaryError&gt;&gt; GetHumanReadableSummaryAsResult(GetHumanReadableSummaryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetOrganizationsAccessReport(GetOrganizationsAccessReportOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the service last accessed data report for Organizations that was previously generated using the GenerateOrganizationsAccessReport operation. This operation retrieves the status of your report job and the report contents. Depending on the parameters that you passed when you generated the report, the data returned could include different information. For details, see GenerateOrganizationsAccessReport. To call this operation, you must be signed in to the management account in your organization. SCPs must be enabled for your organization root. You must have permissions to perform this operation. For more information, see Refining permissions using service last accessed data in the IAM User Guide. For each service that principals in an account (root user, IAM users, or IAM roles) could access using SCPs, the operation returns details about the most recent access attempt. If there was no attempt, the service is listed without details about the most recent attempt to access the service. If the operation fails, it returns the reason that it failed. By default, the list is sorted by service namespace.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetOrganizationsAccessReport(new GetOrganizationsAccessReportOperationRequest
    {
        Body = new ActionGetOrganizationsAccessReportRequest { JobId = "some example string" },
    });
}
catch (ApiException<GetOrganizationsAccessReportError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetOrganizationsAccessReportAsResult(
    new GetOrganizationsAccessReportOperationRequest
    {
        Body = new ActionGetOrganizationsAccessReportRequest { JobId = "some example string" },
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetOrganizationsAccessReportOperationRequest](src/AmazonIam/Requests/Operations/GetOrganizationsAccessReportOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[GetOrganizationsAccessReportError](src/AmazonIam/Errors/GetOrganizationsAccessReportError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetOrganizationsAccessReportError&gt;&gt; GetOrganizationsAccessReportAsResult(GetOrganizationsAccessReportOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetOutboundWebIdentityFederationInfo(GetOutboundWebIdentityFederationInfoRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the configuration information for the outbound identity federation feature in your Amazon Web Services account. The response includes the unique issuer URL for your Amazon Web Services account and the current enabled/disabled status of the feature. Use this operation to obtain the issuer URL that you need to configure trust relationships with external services.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetOutboundWebIdentityFederationInfo(new GetOutboundWebIdentityFederationInfoRequest
    {
        Body = new ActionGetOutboundWebIdentityFederationInfoRequest(),
    });
}
catch (ApiException<GetOutboundWebIdentityFederationInfoError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetOutboundWebIdentityFederationInfoAsResult(
    new GetOutboundWebIdentityFederationInfoRequest { Body = new ActionGetOutboundWebIdentityFederationInfoRequest() });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetOutboundWebIdentityFederationInfoRequest](src/AmazonIam/Requests/Operations/GetOutboundWebIdentityFederationInfoRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[GetOutboundWebIdentityFederationInfoError](src/AmazonIam/Errors/GetOutboundWebIdentityFederationInfoError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetOutboundWebIdentityFederationInfoError&gt;&gt; GetOutboundWebIdentityFederationInfoAsResult(GetOutboundWebIdentityFederationInfoRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetRoleTemplateVersion(GetRoleTemplateVersionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about a version of the specified role template. Role templates define a reusable configuration—including role name and path patterns, trust policy, inline and managed policies, permissions boundary, tags, and maximum session duration—that you use to create IAM roles with AcquireRole. If you do not specify a minor version, the service returns the template's default minor version.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetRoleTemplateVersion(new GetRoleTemplateVersionOperationRequest
    {
        Body = new ActionGetRoleTemplateVersionRequest { TemplateArn = "some example string" },
    });
}
catch (ApiException<GetRoleTemplateVersionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetRoleTemplateVersionAsResult(new GetRoleTemplateVersionOperationRequest
{
    Body = new ActionGetRoleTemplateVersionRequest { TemplateArn = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetRoleTemplateVersionOperationRequest](src/AmazonIam/Requests/Operations/GetRoleTemplateVersionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[GetRoleTemplateVersionError](src/AmazonIam/Errors/GetRoleTemplateVersionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetRoleTemplateVersionError&gt;&gt; GetRoleTemplateVersionAsResult(GetRoleTemplateVersionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetServiceLinkedRoleDeletionStatus(GetServiceLinkedRoleDeletionStatusOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the status of your service-linked role deletion. After you use DeleteServiceLinkedRole to submit a service-linked role for deletion, you can use the DeletionTaskId parameter in GetServiceLinkedRoleDeletionStatus to check the status of the deletion. If the deletion fails, this operation returns the reason that it failed, if that information is returned by the service.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetServiceLinkedRoleDeletionStatus(new GetServiceLinkedRoleDeletionStatusOperationRequest
    {
        Body = new ActionGetServiceLinkedRoleDeletionStatusRequest { DeletionTaskId = "some example string" },
    });
}
catch (ApiException<GetServiceLinkedRoleDeletionStatusError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetServiceLinkedRoleDeletionStatusAsResult(
    new GetServiceLinkedRoleDeletionStatusOperationRequest
    {
        Body = new ActionGetServiceLinkedRoleDeletionStatusRequest { DeletionTaskId = "some example string" },
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetServiceLinkedRoleDeletionStatusOperationRequest](src/AmazonIam/Requests/Operations/GetServiceLinkedRoleDeletionStatusOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[GetServiceLinkedRoleDeletionStatusError](src/AmazonIam/Errors/GetServiceLinkedRoleDeletionStatusError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetServiceLinkedRoleDeletionStatusError&gt;&gt; GetServiceLinkedRoleDeletionStatusAsResult(GetServiceLinkedRoleDeletionStatusOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetSessionToken(GetSessionTokenOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a set of temporary credentials for an Amazon Web Services account or IAM user. The credentials consist of an access key ID, a secret access key, and a security token. Typically, you use GetSessionToken if you want to use MFA to protect programmatic calls to specific Amazon Web Services API operations like Amazon EC2 StopInstances. MFA-enabled IAM users must call GetSessionToken and submit an MFA code that is associated with their MFA device. Using the temporary security credentials that the call returns, IAM users can then make programmatic calls to API operations that require MFA authentication. An incorrect MFA code causes the API to return an access denied error. For a comparison of GetSessionToken with the other API operations that produce temporary credentials, see Requesting Temporary Security Credentials and Compare STS credentials in the IAM User Guide. No permissions are required for users to perform this operation. The purpose of the sts:GetSessionToken operation is to authenticate the user using MFA. You cannot use policies to control authentication operations. For more information, see Permissions for GetSessionToken in the IAM User Guide. Session Duration The G

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetSessionToken(new GetSessionTokenOperationRequest
    {
        Body = new ActionGetSessionTokenRequest(),
    });
}
catch (ApiException<GetSessionTokenError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetSessionTokenAsResult(new GetSessionTokenOperationRequest
{
    Body = new ActionGetSessionTokenRequest(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetSessionTokenOperationRequest](src/AmazonIam/Requests/Operations/GetSessionTokenOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[GetSessionTokenError](src/AmazonIam/Errors/GetSessionTokenError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetSessionTokenError&gt;&gt; GetSessionTokenAsResult(GetSessionTokenOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SubjectDetailResponse&gt; GetSubject(GetSubjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets a subject, which associates a certificate identity with authentication attempts. The subject stores auditing information such as the status of the last authentication attempt, the certificate data used in the attempt, and the last time the associated identity attempted authentication. Required permissions: rolesanywhere:GetSubject.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetSubject(new GetSubjectRequest { SubjectId = "some example string" });
    // TODO: Handle 'response' of type SubjectDetailResponse
}
catch (ApiException<GetSubjectError> ex)
{
    if (ex.Error.TryGetAccessDeniedException(out var error))
    {
        // TODO: Handle 'error' of type AccessDeniedException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetSubjectAsResult(new GetSubjectRequest { SubjectId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type SubjectDetailResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetAccessDeniedException(out var payload))
    {
        // TODO: Handle 'payload' of type AccessDeniedException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetSubjectRequest](src/AmazonIam/Requests/Operations/GetSubjectRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SubjectDetailResponse](src/AmazonIam/Models/SubjectDetailResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[GetSubjectError](src/AmazonIam/Errors/GetSubjectError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;SubjectDetailResponse, GetSubjectError&gt;&gt; GetSubjectAsResult(GetSubjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetWebIdentityToken(GetWebIdentityTokenOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a signed JSON Web Token (JWT) that represents the calling Amazon Web Services identity. The returned JWT can be used to authenticate with external services that support OIDC discovery. The token is signed by Amazon Web Services STS and can be publicly verified using the verification keys published at the issuer's JWKS endpoint. The GetWebIdentityToken API is not available on the STS Global endpoint.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetWebIdentityToken(new GetWebIdentityTokenOperationRequest
    {
        Body = new ActionGetWebIdentityTokenRequest
        {
            Audience = ["some example string"],
            SigningAlgorithm = "some example string",
        },
    });
}
catch (ApiException<GetWebIdentityTokenError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetWebIdentityTokenAsResult(new GetWebIdentityTokenOperationRequest
{
    Body = new ActionGetWebIdentityTokenRequest
    {
        Audience = ["some example string"],
        SigningAlgorithm = "some example string",
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetWebIdentityTokenOperationRequest](src/AmazonIam/Requests/Operations/GetWebIdentityTokenOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[GetWebIdentityTokenError](src/AmazonIam/Errors/GetWebIdentityTokenError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetWebIdentityTokenError&gt;&gt; GetWebIdentityTokenAsResult(GetWebIdentityTokenOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CrlDetailResponse&gt; ImportCrl2(ImportCrl2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Imports the certificate revocation list (CRL). A CRL is a list of certificates that have been revoked by the issuing certificate Authority (CA).In order to be properly imported, a CRL must be in PEM format. IAM Roles Anywhere validates against the CRL before issuing credentials. Required permissions: rolesanywhere:ImportCrl.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ImportCrl2(new ImportCrl2Request());
    // TODO: Handle 'response' of type CrlDetailResponse
}
catch (ApiException<ImportCrl2Error> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ImportCrl2AsResult(new ImportCrl2Request());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CrlDetailResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ImportCrl2Request](src/AmazonIam/Requests/Operations/ImportCrl2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CrlDetailResponse](src/AmazonIam/Models/CrlDetailResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[ImportCrl2Error](src/AmazonIam/Errors/ImportCrl2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CrlDetailResponse, ImportCrl2Error&gt;&gt; ImportCrl2AsResult(ImportCrl2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListAccountAliases(ListAccountAliasesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the account alias associated with the Amazon Web Services account (Note: you can have only one). For information about using an Amazon Web Services account alias, see Creating, deleting, and listing an Amazon Web Services account alias in the IAM User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListAccountAliases(new ListAccountAliasesOperationRequest
    {
        Body = new ActionListAccountAliasesRequest(),
    });
}
catch (ApiException<ListAccountAliasesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListAccountAliasesAsResult(new ListAccountAliasesOperationRequest
{
    Body = new ActionListAccountAliasesRequest(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAccountAliasesOperationRequest](src/AmazonIam/Requests/Operations/ListAccountAliasesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[ListAccountAliasesError](src/AmazonIam/Errors/ListAccountAliasesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListAccountAliasesError&gt;&gt; ListAccountAliasesAsResult(ListAccountAliasesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListAttachedGroupPolicies(ListAttachedGroupPoliciesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all managed policies that are attached to the specified IAM group. An IAM group can also have inline policies embedded with it. To list the inline policies for a group, use ListGroupPolicies. For information about policies, see Managed policies and inline policies in the IAM User Guide. You can paginate the results using the MaxItems and Marker parameters. You can use the PathPrefix parameter to limit the list of policies to only those matching the specified path prefix. If there are no policies attached to the specified group (or none that match the specified path prefix), the operation returns an empty list.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListAttachedGroupPolicies(new ListAttachedGroupPoliciesOperationRequest
    {
        Body = new ActionListAttachedGroupPoliciesRequest { GroupName = "some example string" },
    });
}
catch (ApiException<ListAttachedGroupPoliciesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListAttachedGroupPoliciesAsResult(new ListAttachedGroupPoliciesOperationRequest
{
    Body = new ActionListAttachedGroupPoliciesRequest { GroupName = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAttachedGroupPoliciesOperationRequest](src/AmazonIam/Requests/Operations/ListAttachedGroupPoliciesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[ListAttachedGroupPoliciesError](src/AmazonIam/Errors/ListAttachedGroupPoliciesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListAttachedGroupPoliciesError&gt;&gt; ListAttachedGroupPoliciesAsResult(ListAttachedGroupPoliciesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListAttachedRolePolicies(ListAttachedRolePoliciesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all managed policies that are attached to the specified IAM role. An IAM role can also have inline policies embedded with it. To list the inline policies for a role, use ListRolePolicies. For information about policies, see Managed policies and inline policies in the IAM User Guide. You can paginate the results using the MaxItems and Marker parameters. You can use the PathPrefix parameter to limit the list of policies to only those matching the specified path prefix. If there are no policies attached to the specified role (or none that match the specified path prefix), the operation returns an empty list.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListAttachedRolePolicies(new ListAttachedRolePoliciesOperationRequest
    {
        Body = new ActionListAttachedRolePoliciesRequest { RoleName = "some example string" },
    });
}
catch (ApiException<ListAttachedRolePoliciesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListAttachedRolePoliciesAsResult(new ListAttachedRolePoliciesOperationRequest
{
    Body = new ActionListAttachedRolePoliciesRequest { RoleName = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAttachedRolePoliciesOperationRequest](src/AmazonIam/Requests/Operations/ListAttachedRolePoliciesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[ListAttachedRolePoliciesError](src/AmazonIam/Errors/ListAttachedRolePoliciesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListAttachedRolePoliciesError&gt;&gt; ListAttachedRolePoliciesAsResult(ListAttachedRolePoliciesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListAttachedUserPolicies(ListAttachedUserPoliciesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all managed policies that are attached to the specified IAM user. An IAM user can also have inline policies embedded with it. To list the inline policies for a user, use ListUserPolicies. For information about policies, see Managed policies and inline policies in the IAM User Guide. You can paginate the results using the MaxItems and Marker parameters. You can use the PathPrefix parameter to limit the list of policies to only those matching the specified path prefix. If there are no policies attached to the specified group (or none that match the specified path prefix), the operation returns an empty list.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListAttachedUserPolicies(new ListAttachedUserPoliciesOperationRequest
    {
        Body = new ActionListAttachedUserPoliciesRequest { UserName = "some example string" },
    });
}
catch (ApiException<ListAttachedUserPoliciesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListAttachedUserPoliciesAsResult(new ListAttachedUserPoliciesOperationRequest
{
    Body = new ActionListAttachedUserPoliciesRequest { UserName = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAttachedUserPoliciesOperationRequest](src/AmazonIam/Requests/Operations/ListAttachedUserPoliciesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[ListAttachedUserPoliciesError](src/AmazonIam/Errors/ListAttachedUserPoliciesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListAttachedUserPoliciesError&gt;&gt; ListAttachedUserPoliciesAsResult(ListAttachedUserPoliciesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListCrlsResponse&gt; ListCrls2(ListCrls2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all certificate revocation lists (CRL) in the authenticated account and Amazon Web Services Region. Required permissions: rolesanywhere:ListCrls.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListCrls2(new ListCrls2Request());
    // TODO: Handle 'response' of type ListCrlsResponse
}
catch (ApiException<ListCrls2Error> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListCrls2AsResult(new ListCrls2Request());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListCrlsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListCrls2Request](src/AmazonIam/Requests/Operations/ListCrls2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListCrlsResponse](src/AmazonIam/Models/ListCrlsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[ListCrls2Error](src/AmazonIam/Errors/ListCrls2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListCrlsResponse, ListCrls2Error&gt;&gt; ListCrls2AsResult(ListCrls2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListEntitiesForPolicy(ListEntitiesForPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all IAM users, groups, and roles that the specified managed policy is attached to. You can use the optional EntityFilter parameter to limit the results to a particular type of entity (users, groups, or roles). For example, to list only the roles that are attached to the specified policy, set EntityFilter to Role. You can paginate the results using the MaxItems and Marker parameters.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListEntitiesForPolicy(new ListEntitiesForPolicyOperationRequest
    {
        Body = new ActionListEntitiesForPolicyRequest { PolicyArn = "some example string" },
    });
}
catch (ApiException<ListEntitiesForPolicyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListEntitiesForPolicyAsResult(new ListEntitiesForPolicyOperationRequest
{
    Body = new ActionListEntitiesForPolicyRequest { PolicyArn = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListEntitiesForPolicyOperationRequest](src/AmazonIam/Requests/Operations/ListEntitiesForPolicyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[ListEntitiesForPolicyError](src/AmazonIam/Errors/ListEntitiesForPolicyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListEntitiesForPolicyError&gt;&gt; ListEntitiesForPolicyAsResult(ListEntitiesForPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListInstanceProfileTags(ListInstanceProfileTagsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the tags that are attached to the specified IAM instance profile. The returned list of tags is sorted by tag key. For more information about tagging, see Tagging IAM resources in the IAM User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListInstanceProfileTags(new ListInstanceProfileTagsOperationRequest
    {
        Body = new ActionListInstanceProfileTagsRequest { InstanceProfileName = "some example string" },
    });
}
catch (ApiException<ListInstanceProfileTagsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListInstanceProfileTagsAsResult(new ListInstanceProfileTagsOperationRequest
{
    Body = new ActionListInstanceProfileTagsRequest { InstanceProfileName = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListInstanceProfileTagsOperationRequest](src/AmazonIam/Requests/Operations/ListInstanceProfileTagsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[ListInstanceProfileTagsError](src/AmazonIam/Errors/ListInstanceProfileTagsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListInstanceProfileTagsError&gt;&gt; ListInstanceProfileTagsAsResult(ListInstanceProfileTagsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListMfaDeviceTags(ListMfaDeviceTagsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the tags that are attached to the specified IAM virtual multi-factor authentication (MFA) device. The returned list of tags is sorted by tag key. For more information about tagging, see Tagging IAM resources in the IAM User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListMfaDeviceTags(new ListMfaDeviceTagsOperationRequest
    {
        Body = new ActionListMfaDeviceTagsRequest { SerialNumber = "some example string" },
    });
}
catch (ApiException<ListMfaDeviceTagsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListMfaDeviceTagsAsResult(new ListMfaDeviceTagsOperationRequest
{
    Body = new ActionListMfaDeviceTagsRequest { SerialNumber = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListMfaDeviceTagsOperationRequest](src/AmazonIam/Requests/Operations/ListMfaDeviceTagsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[ListMfaDeviceTagsError](src/AmazonIam/Errors/ListMfaDeviceTagsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListMfaDeviceTagsError&gt;&gt; ListMfaDeviceTagsAsResult(ListMfaDeviceTagsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListOpenIdConnectProviderTags(ListOpenIdConnectProviderTagsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the tags that are attached to the specified OpenID Connect (OIDC)-compatible identity provider. The returned list of tags is sorted by tag key. For more information, see About web identity federation. For more information about tagging, see Tagging IAM resources in the IAM User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListOpenIdConnectProviderTags(new ListOpenIdConnectProviderTagsOperationRequest
    {
        Body = new ActionListOpenIdConnectProviderTagsRequest { OpenIdConnectProviderArn = "some example string" },
    });
}
catch (ApiException<ListOpenIdConnectProviderTagsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListOpenIdConnectProviderTagsAsResult(
    new ListOpenIdConnectProviderTagsOperationRequest
    {
        Body = new ActionListOpenIdConnectProviderTagsRequest { OpenIdConnectProviderArn = "some example string" },
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListOpenIdConnectProviderTagsOperationRequest](src/AmazonIam/Requests/Operations/ListOpenIdConnectProviderTagsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[ListOpenIdConnectProviderTagsError](src/AmazonIam/Errors/ListOpenIdConnectProviderTagsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListOpenIdConnectProviderTagsError&gt;&gt; ListOpenIdConnectProviderTagsAsResult(ListOpenIdConnectProviderTagsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListOrganizationsFeatures(ListOrganizationsFeaturesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the centralized root access features enabled for your organization. For more information, see Centrally manage root access for member accounts.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListOrganizationsFeatures(new ListOrganizationsFeaturesRequest
    {
        Body = new ActionListOrganizationsFeaturesRequest(),
    });
}
catch (ApiException<ListOrganizationsFeaturesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListOrganizationsFeaturesAsResult(new ListOrganizationsFeaturesRequest
{
    Body = new ActionListOrganizationsFeaturesRequest(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListOrganizationsFeaturesRequest](src/AmazonIam/Requests/Operations/ListOrganizationsFeaturesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[ListOrganizationsFeaturesError](src/AmazonIam/Errors/ListOrganizationsFeaturesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListOrganizationsFeaturesError&gt;&gt; ListOrganizationsFeaturesAsResult(ListOrganizationsFeaturesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListPoliciesGrantingServiceAccess(ListPoliciesGrantingServiceAccessOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a list of policies that the IAM identity (user, group, or role) can use to access each specified service. This operation does not use other policy types when determining whether a resource could access a service. These other policy types include resource-based policies, access control lists, Organizations policies, IAM permissions boundaries, and STS assume role policies. It only applies permissions policy logic. For more about the evaluation of policy types, see Evaluating policies in the IAM User Guide. The list of policies returned by the operation depends on the ARN of the identity that you provide. User – The list of policies includes the managed and inline policies that are attached to the user directly. The list also includes any additional managed and inline policies that are attached to the group to which the user belongs. Group – The list of policies includes only the managed and inline policies that are attached to the group directly. Policies that are attached to the group’s user are not included. Role – The list of policies includes only the managed and inline policies that are attached to the role. For each managed policy, this operation returns the ARN and

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListPoliciesGrantingServiceAccess(new ListPoliciesGrantingServiceAccessOperationRequest
    {
        Body = new ActionListPoliciesGrantingServiceAccessRequest
        {
            Arn = "some example string",
            ServiceNamespaces = ["some example string"],
        },
    });
}
catch (ApiException<ListPoliciesGrantingServiceAccessError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListPoliciesGrantingServiceAccessAsResult(
    new ListPoliciesGrantingServiceAccessOperationRequest
    {
        Body = new ActionListPoliciesGrantingServiceAccessRequest
        {
            Arn = "some example string",
            ServiceNamespaces = ["some example string"],
        },
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListPoliciesGrantingServiceAccessOperationRequest](src/AmazonIam/Requests/Operations/ListPoliciesGrantingServiceAccessOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[ListPoliciesGrantingServiceAccessError](src/AmazonIam/Errors/ListPoliciesGrantingServiceAccessError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListPoliciesGrantingServiceAccessError&gt;&gt; ListPoliciesGrantingServiceAccessAsResult(ListPoliciesGrantingServiceAccessOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListPolicyTags(ListPolicyTagsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the tags that are attached to the specified IAM customer managed policy. The returned list of tags is sorted by tag key. For more information about tagging, see Tagging IAM resources in the IAM User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListPolicyTags(new ListPolicyTagsOperationRequest
    {
        Body = new ActionListPolicyTagsRequest { PolicyArn = "some example string" },
    });
}
catch (ApiException<ListPolicyTagsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListPolicyTagsAsResult(new ListPolicyTagsOperationRequest
{
    Body = new ActionListPolicyTagsRequest { PolicyArn = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListPolicyTagsOperationRequest](src/AmazonIam/Requests/Operations/ListPolicyTagsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[ListPolicyTagsError](src/AmazonIam/Errors/ListPolicyTagsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListPolicyTagsError&gt;&gt; ListPolicyTagsAsResult(ListPolicyTagsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListProfilesResponse&gt; ListProfiles(ListProfilesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all profiles in the authenticated account and Amazon Web Services Region. Required permissions: rolesanywhere:ListProfiles.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListProfiles(new ListProfilesRequest());
    // TODO: Handle 'response' of type ListProfilesResponse
}
catch (ApiException<ListProfilesError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListProfilesAsResult(new ListProfilesRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListProfilesResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListProfilesRequest](src/AmazonIam/Requests/Operations/ListProfilesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListProfilesResponse](src/AmazonIam/Models/ListProfilesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[ListProfilesError](src/AmazonIam/Errors/ListProfilesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListProfilesResponse, ListProfilesError&gt;&gt; ListProfilesAsResult(ListProfilesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListRoleTags(ListRoleTagsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the tags that are attached to the specified role. The returned list of tags is sorted by tag key. For more information about tagging, see Tagging IAM resources in the IAM User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListRoleTags(new ListRoleTagsOperationRequest
    {
        Body = new ActionListRoleTagsRequest { RoleName = "some example string" },
    });
}
catch (ApiException<ListRoleTagsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListRoleTagsAsResult(new ListRoleTagsOperationRequest
{
    Body = new ActionListRoleTagsRequest { RoleName = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListRoleTagsOperationRequest](src/AmazonIam/Requests/Operations/ListRoleTagsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[ListRoleTagsError](src/AmazonIam/Errors/ListRoleTagsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListRoleTagsError&gt;&gt; ListRoleTagsAsResult(ListRoleTagsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListSamlProviderTags(ListSamlProviderTagsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the tags that are attached to the specified Security Assertion Markup Language (SAML) identity provider. The returned list of tags is sorted by tag key. For more information, see About SAML 2.0-based federation. For more information about tagging, see Tagging IAM resources in the IAM User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListSamlProviderTags(new ListSamlProviderTagsOperationRequest
    {
        Body = new ActionListSamlProviderTagsRequest { SamlProviderArn = "some example string" },
    });
}
catch (ApiException<ListSamlProviderTagsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListSamlProviderTagsAsResult(new ListSamlProviderTagsOperationRequest
{
    Body = new ActionListSamlProviderTagsRequest { SamlProviderArn = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListSamlProviderTagsOperationRequest](src/AmazonIam/Requests/Operations/ListSamlProviderTagsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[ListSamlProviderTagsError](src/AmazonIam/Errors/ListSamlProviderTagsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListSamlProviderTagsError&gt;&gt; ListSamlProviderTagsAsResult(ListSamlProviderTagsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListServerCertificateTags(ListServerCertificateTagsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the tags that are attached to the specified IAM server certificate. The returned list of tags is sorted by tag key. For more information about tagging, see Tagging IAM resources in the IAM User Guide. For certificates in a Region supported by Certificate Manager (ACM), we recommend that you don't use IAM server certificates. Instead, use ACM to provision, manage, and deploy your server certificates. For more information about IAM server certificates, Working with server certificates in the IAM User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListServerCertificateTags(new ListServerCertificateTagsOperationRequest
    {
        Body = new ActionListServerCertificateTagsRequest { ServerCertificateName = "some example string" },
    });
}
catch (ApiException<ListServerCertificateTagsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListServerCertificateTagsAsResult(new ListServerCertificateTagsOperationRequest
{
    Body = new ActionListServerCertificateTagsRequest { ServerCertificateName = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListServerCertificateTagsOperationRequest](src/AmazonIam/Requests/Operations/ListServerCertificateTagsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[ListServerCertificateTagsError](src/AmazonIam/Errors/ListServerCertificateTagsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListServerCertificateTagsError&gt;&gt; ListServerCertificateTagsAsResult(ListServerCertificateTagsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListSubjectsResponse&gt; ListSubjects(ListSubjectsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the subjects in the authenticated account and Amazon Web Services Region. Required permissions: rolesanywhere:ListSubjects.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListSubjects(new ListSubjectsRequest());
    // TODO: Handle 'response' of type ListSubjectsResponse
}
catch (ApiException<ListSubjectsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListSubjectsAsResult(new ListSubjectsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListSubjectsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListSubjectsRequest](src/AmazonIam/Requests/Operations/ListSubjectsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListSubjectsResponse](src/AmazonIam/Models/ListSubjectsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[ListSubjectsError](src/AmazonIam/Errors/ListSubjectsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListSubjectsResponse, ListSubjectsError&gt;&gt; ListSubjectsAsResult(ListSubjectsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListTagsForResourceResponse&gt; ListTagsForResource(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the tags attached to the resource. Required permissions: rolesanywhere:ListTagsForResource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListTagsForResource(new ListTagsForResourceRequest
    {
        ResourceArn = "some example string",
    });
    // TODO: Handle 'response' of type ListTagsForResourceResponse
}
catch (ApiException<ListTagsForResourceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListTagsForResourceAsResult(new ListTagsForResourceRequest
{
    ResourceArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListTagsForResourceResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTagsForResourceRequest](src/AmazonIam/Requests/Operations/ListTagsForResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListTagsForResourceResponse](src/AmazonIam/Models/ListTagsForResourceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[ListTagsForResourceError](src/AmazonIam/Errors/ListTagsForResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListTagsForResourceResponse, ListTagsForResourceError&gt;&gt; ListTagsForResourceAsResult(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListTrustAnchorsResponse&gt; ListTrustAnchors(ListTrustAnchorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the trust anchors in the authenticated account and Amazon Web Services Region. Required permissions: rolesanywhere:ListTrustAnchors.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListTrustAnchors(new ListTrustAnchorsRequest());
    // TODO: Handle 'response' of type ListTrustAnchorsResponse
}
catch (ApiException<ListTrustAnchorsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListTrustAnchorsAsResult(new ListTrustAnchorsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListTrustAnchorsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTrustAnchorsRequest](src/AmazonIam/Requests/Operations/ListTrustAnchorsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListTrustAnchorsResponse](src/AmazonIam/Models/ListTrustAnchorsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[ListTrustAnchorsError](src/AmazonIam/Errors/ListTrustAnchorsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListTrustAnchorsResponse, ListTrustAnchorsError&gt;&gt; ListTrustAnchorsAsResult(ListTrustAnchorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListUserTags(ListUserTagsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the tags that are attached to the specified IAM user. The returned list of tags is sorted by tag key. For more information about tagging, see Tagging IAM resources in the IAM User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListUserTags(new ListUserTagsOperationRequest
    {
        Body = new ActionListUserTagsRequest { UserName = "some example string" },
    });
}
catch (ApiException<ListUserTagsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListUserTagsAsResult(new ListUserTagsOperationRequest
{
    Body = new ActionListUserTagsRequest { UserName = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListUserTagsOperationRequest](src/AmazonIam/Requests/Operations/ListUserTagsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[ListUserTagsError](src/AmazonIam/Errors/ListUserTagsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListUserTagsError&gt;&gt; ListUserTagsAsResult(ListUserTagsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutAccountProperties(PutAccountPropertiesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Sets account-level properties for the caller's Amazon Web Services account. Account properties are configuration settings that control account-wide IAM features such as Role Manager. Specify properties as key-value pairs in Namespace/PropertyName format. All properties in a single request must belong to the same namespace. Use GetAccountProperties to view the current properties.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.PutAccountProperties(new PutAccountPropertiesOperationRequest
    {
        Body = new ActionPutAccountPropertiesRequest
        {
            Properties = new Dictionary<string, string> { ["key"] = "some example string" },
        },
    });
}
catch (ApiException<PutAccountPropertiesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.PutAccountPropertiesAsResult(new PutAccountPropertiesOperationRequest
{
    Body = new ActionPutAccountPropertiesRequest
    {
        Properties = new Dictionary<string, string> { ["key"] = "some example string" },
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutAccountPropertiesOperationRequest](src/AmazonIam/Requests/Operations/PutAccountPropertiesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[PutAccountPropertiesError](src/AmazonIam/Errors/PutAccountPropertiesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, PutAccountPropertiesError&gt;&gt; PutAccountPropertiesAsResult(PutAccountPropertiesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PutAttributeMappingResponse&gt; PutAttributeMapping(PutAttributeMappingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Put an entry in the attribute mapping rules that will be enforced by a given profile. A mapping specifies a certificate field and one or more specifiers that have contextual meanings.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.PutAttributeMapping(new PutAttributeMappingRequest
    {
        ProfileId = "some example string",
        Body = new ProfilesMappingsRequest
        {
            CertificateField = "x509Subject",
            MappingRules = [new MappingRule { Specifier = "CN" }],
        },
    });
    // TODO: Handle 'response' of type PutAttributeMappingResponse
}
catch (ApiException<PutAttributeMappingError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.PutAttributeMappingAsResult(new PutAttributeMappingRequest
{
    ProfileId = "some example string",
    Body = new ProfilesMappingsRequest
    {
        CertificateField = "x509Subject",
        MappingRules = [new MappingRule { Specifier = "CN" }],
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type PutAttributeMappingResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutAttributeMappingRequest](src/AmazonIam/Requests/Operations/PutAttributeMappingRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PutAttributeMappingResponse](src/AmazonIam/Models/PutAttributeMappingResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[PutAttributeMappingError](src/AmazonIam/Errors/PutAttributeMappingError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;PutAttributeMappingResponse, PutAttributeMappingError&gt;&gt; PutAttributeMappingAsResult(PutAttributeMappingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PutNotificationSettingsResponse&gt; PutNotificationSettings(PutNotificationSettingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Attaches a list of notification settings to a trust anchor. A notification setting includes information such as event name, threshold, status of the notification setting, and the channel to notify. Required permissions: rolesanywhere:PutNotificationSettings.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.PutNotificationSettings(new PutNotificationSettingsRequest
    {
        Body = new PutNotificationsSettingsRequest
        {
            TrustAnchorId = "c2505e61-2fc1-4a18-9fcf-94e18a22928b",
            NotificationSettings = [
                new NotificationSetting { Enabled = true, Event = "END_ENTITY_CERTIFICATE_EXPIRY", Threshold = 10 },
            ],
        },
    });
    // TODO: Handle 'response' of type PutNotificationSettingsResponse
}
catch (ApiException<PutNotificationSettingsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.PutNotificationSettingsAsResult(new PutNotificationSettingsRequest
{
    Body = new PutNotificationsSettingsRequest
    {
        TrustAnchorId = "c2505e61-2fc1-4a18-9fcf-94e18a22928b",
        NotificationSettings = [
            new NotificationSetting { Enabled = true, Event = "END_ENTITY_CERTIFICATE_EXPIRY", Threshold = 10 },
        ],
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type PutNotificationSettingsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutNotificationSettingsRequest](src/AmazonIam/Requests/Operations/PutNotificationSettingsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PutNotificationSettingsResponse](src/AmazonIam/Models/PutNotificationSettingsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[PutNotificationSettingsError](src/AmazonIam/Errors/PutNotificationSettingsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;PutNotificationSettingsResponse, PutNotificationSettingsError&gt;&gt; PutNotificationSettingsAsResult(PutNotificationSettingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutRolePermissionsBoundary(PutRolePermissionsBoundaryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds or updates the policy that is specified as the IAM role's permissions boundary. You can use an Amazon Web Services managed policy or a customer managed policy to set the boundary for a role. Use the boundary to control the maximum permissions that the role can have. Setting a permissions boundary is an advanced feature that can affect the permissions for the role. You cannot set the boundary for a service-linked role. Policies used as permissions boundaries do not provide permissions. You must also attach a permissions policy to the role. To learn how the effective permissions for a role are evaluated, see IAM JSON policy evaluation logic in the IAM User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.PutRolePermissionsBoundary(new PutRolePermissionsBoundaryOperationRequest
    {
        Body = new ActionPutRolePermissionsBoundaryRequest
        {
            RoleName = "some example string",
            PermissionsBoundary = "some example string",
        },
    });
}
catch (ApiException<PutRolePermissionsBoundaryError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.PutRolePermissionsBoundaryAsResult(new PutRolePermissionsBoundaryOperationRequest
{
    Body = new ActionPutRolePermissionsBoundaryRequest
    {
        RoleName = "some example string",
        PermissionsBoundary = "some example string",
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutRolePermissionsBoundaryOperationRequest](src/AmazonIam/Requests/Operations/PutRolePermissionsBoundaryOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[PutRolePermissionsBoundaryError](src/AmazonIam/Errors/PutRolePermissionsBoundaryError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, PutRolePermissionsBoundaryError&gt;&gt; PutRolePermissionsBoundaryAsResult(PutRolePermissionsBoundaryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutUserPermissionsBoundary(PutUserPermissionsBoundaryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds or updates the policy that is specified as the IAM user's permissions boundary. You can use an Amazon Web Services managed policy or a customer managed policy to set the boundary for a user. Use the boundary to control the maximum permissions that the user can have. Setting a permissions boundary is an advanced feature that can affect the permissions for the user. Policies that are used as permissions boundaries do not provide permissions. You must also attach a permissions policy to the user. To learn how the effective permissions for a user are evaluated, see IAM JSON policy evaluation logic in the IAM User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.PutUserPermissionsBoundary(new PutUserPermissionsBoundaryOperationRequest
    {
        Body = new ActionPutUserPermissionsBoundaryRequest
        {
            UserName = "some example string",
            PermissionsBoundary = "some example string",
        },
    });
}
catch (ApiException<PutUserPermissionsBoundaryError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.PutUserPermissionsBoundaryAsResult(new PutUserPermissionsBoundaryOperationRequest
{
    Body = new ActionPutUserPermissionsBoundaryRequest
    {
        UserName = "some example string",
        PermissionsBoundary = "some example string",
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutUserPermissionsBoundaryOperationRequest](src/AmazonIam/Requests/Operations/PutUserPermissionsBoundaryOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[PutUserPermissionsBoundaryError](src/AmazonIam/Errors/PutUserPermissionsBoundaryError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, PutUserPermissionsBoundaryError&gt;&gt; PutUserPermissionsBoundaryAsResult(PutUserPermissionsBoundaryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RemoveClientIdFromOpenIdConnectProvider(RemoveClientIdFromOpenIdConnectProviderOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes the specified client ID (also known as audience) from the list of client IDs registered for the specified IAM OpenID Connect (OIDC) provider resource object. This operation is idempotent; it does not fail or return an error if you try to remove a client ID that does not exist.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.RemoveClientIdFromOpenIdConnectProvider(
        new RemoveClientIdFromOpenIdConnectProviderOperationRequest
        {
            Body = new ActionRemoveClientIdFromOpenIdConnectProviderRequest
            {
                OpenIdConnectProviderArn = "some example string",
                ClientId = "some example string",
            },
        });
}
catch (ApiException<RemoveClientIdFromOpenIdConnectProviderError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.RemoveClientIdFromOpenIdConnectProviderAsResult(
    new RemoveClientIdFromOpenIdConnectProviderOperationRequest
    {
        Body = new ActionRemoveClientIdFromOpenIdConnectProviderRequest
        {
            OpenIdConnectProviderArn = "some example string",
            ClientId = "some example string",
        },
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RemoveClientIdFromOpenIdConnectProviderOperationRequest](src/AmazonIam/Requests/Operations/RemoveClientIdFromOpenIdConnectProviderOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[RemoveClientIdFromOpenIdConnectProviderError](src/AmazonIam/Errors/RemoveClientIdFromOpenIdConnectProviderError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, RemoveClientIdFromOpenIdConnectProviderError&gt;&gt; RemoveClientIdFromOpenIdConnectProviderAsResult(RemoveClientIdFromOpenIdConnectProviderOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ResetNotificationSettingsResponse&gt; ResetNotificationSettings(ResetNotificationSettingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Resets the custom notification setting to IAM Roles Anywhere default setting. Required permissions: rolesanywhere:ResetNotificationSettings.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ResetNotificationSettings(new ResetNotificationSettingsRequest
    {
        Body = new ResetNotificationsSettingsRequest
        {
            TrustAnchorId = "c2505e61-2fc1-4a18-9fcf-94e18a22928b",
            NotificationSettingKeys = [new NotificationSettingKey { Event = "END_ENTITY_CERTIFICATE_EXPIRY" }],
        },
    });
    // TODO: Handle 'response' of type ResetNotificationSettingsResponse
}
catch (ApiException<ResetNotificationSettingsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ResetNotificationSettingsAsResult(new ResetNotificationSettingsRequest
{
    Body = new ResetNotificationsSettingsRequest
    {
        TrustAnchorId = "c2505e61-2fc1-4a18-9fcf-94e18a22928b",
        NotificationSettingKeys = [new NotificationSettingKey { Event = "END_ENTITY_CERTIFICATE_EXPIRY" }],
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ResetNotificationSettingsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ResetNotificationSettingsRequest](src/AmazonIam/Requests/Operations/ResetNotificationSettingsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ResetNotificationSettingsResponse](src/AmazonIam/Models/ResetNotificationSettingsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[ResetNotificationSettingsError](src/AmazonIam/Errors/ResetNotificationSettingsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ResetNotificationSettingsResponse, ResetNotificationSettingsError&gt;&gt; ResetNotificationSettingsAsResult(ResetNotificationSettingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ResyncMfaDevice(ResyncMfaDeviceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Synchronizes the specified MFA device with its IAM resource object on the Amazon Web Services servers. For more information about creating and working with virtual MFA devices, see Using a virtual MFA device in the IAM User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ResyncMfaDevice(new ResyncMfaDeviceOperationRequest
    {
        Body = new ActionResyncMfaDeviceRequest
        {
            UserName = "some example string",
            SerialNumber = "some example string",
            AuthenticationCode1 = "some example string",
            AuthenticationCode2 = "some example string",
        },
    });
}
catch (ApiException<ResyncMfaDeviceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ResyncMfaDeviceAsResult(new ResyncMfaDeviceOperationRequest
{
    Body = new ActionResyncMfaDeviceRequest
    {
        UserName = "some example string",
        SerialNumber = "some example string",
        AuthenticationCode1 = "some example string",
        AuthenticationCode2 = "some example string",
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ResyncMfaDeviceOperationRequest](src/AmazonIam/Requests/Operations/ResyncMfaDeviceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[ResyncMfaDeviceError](src/AmazonIam/Errors/ResyncMfaDeviceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ResyncMfaDeviceError&gt;&gt; ResyncMfaDeviceAsResult(ResyncMfaDeviceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task SendDelegationToken(SendDelegationTokenOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Sends the exchange token for an accepted delegation request. The exchange token is sent to the partner via an asynchronous notification channel, established by the partner. The delegation request must be in the ACCEPTED state when calling this API. After the SendDelegationToken API call is successful, the request transitions to a FINALIZED state and cannot be rolled back. However, a user may reject an accepted request before the SendDelegationToken API is called. For more details, see Managing Permissions for Delegation Requests.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.SendDelegationToken(new SendDelegationTokenOperationRequest
    {
        Body = new ActionSendDelegationTokenRequest { DelegationRequestId = "some example string" },
    });
}
catch (ApiException<SendDelegationTokenError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.SendDelegationTokenAsResult(new SendDelegationTokenOperationRequest
{
    Body = new ActionSendDelegationTokenRequest { DelegationRequestId = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SendDelegationTokenOperationRequest](src/AmazonIam/Requests/Operations/SendDelegationTokenOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[SendDelegationTokenError](src/AmazonIam/Errors/SendDelegationTokenError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, SendDelegationTokenError&gt;&gt; SendDelegationTokenAsResult(SendDelegationTokenOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task SetDefaultPolicyVersion(SetDefaultPolicyVersionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Sets the specified version of the specified policy as the policy's default (operative) version. This operation affects all users, groups, and roles that the policy is attached to. To list the users, groups, and roles that the policy is attached to, use ListEntitiesForPolicy. For information about managed policies, see Managed policies and inline policies in the IAM User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.SetDefaultPolicyVersion(new SetDefaultPolicyVersionOperationRequest
    {
        Body = new ActionSetDefaultPolicyVersionRequest
        {
            PolicyArn = "some example string",
            VersionId = "some example string",
        },
    });
}
catch (ApiException<SetDefaultPolicyVersionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.SetDefaultPolicyVersionAsResult(new SetDefaultPolicyVersionOperationRequest
{
    Body = new ActionSetDefaultPolicyVersionRequest
    {
        PolicyArn = "some example string",
        VersionId = "some example string",
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SetDefaultPolicyVersionOperationRequest](src/AmazonIam/Requests/Operations/SetDefaultPolicyVersionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[SetDefaultPolicyVersionError](src/AmazonIam/Errors/SetDefaultPolicyVersionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, SetDefaultPolicyVersionError&gt;&gt; SetDefaultPolicyVersionAsResult(SetDefaultPolicyVersionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task SetSecurityTokenServicePreferences(SetSecurityTokenServicePreferencesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Sets the specified version of the global endpoint token as the token version used for the Amazon Web Services account. By default, Security Token Service (STS) is available as a global service, and all STS requests go to a single endpoint at https://sts.amazonaws.com. Amazon Web Services recommends using Regional STS endpoints to reduce latency, build in redundancy, and increase session token availability. For information about Regional endpoints for STS, see Security Token Service endpoints and quotas in the Amazon Web Services General Reference. If you make an STS call to the global endpoint, the resulting session tokens might be valid in some Regions but not others. It depends on the version that is set in this operation. Version 1 tokens are valid only in Amazon Web Services Regions that are available by default. These tokens do not work in manually enabled Regions, such as Asia Pacific (Hong Kong). Version 2 tokens are valid in all Regions. However, version 2 tokens are longer and might affect systems where you temporarily store tokens. For information, see Activating and deactivating STS in an Amazon Web Services Region in the IAM User Guide. To view the current session token

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.SetSecurityTokenServicePreferences(new SetSecurityTokenServicePreferencesOperationRequest
    {
        Body = new ActionSetSecurityTokenServicePreferencesRequest
        {
            GlobalEndpointTokenVersion = GlobalEndpointTokenVersion.V1Token,
        },
    });
}
catch (ApiException<SetSecurityTokenServicePreferencesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.SetSecurityTokenServicePreferencesAsResult(
    new SetSecurityTokenServicePreferencesOperationRequest
    {
        Body = new ActionSetSecurityTokenServicePreferencesRequest
        {
            GlobalEndpointTokenVersion = GlobalEndpointTokenVersion.V1Token,
        },
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SetSecurityTokenServicePreferencesOperationRequest](src/AmazonIam/Requests/Operations/SetSecurityTokenServicePreferencesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[SetSecurityTokenServicePreferencesError](src/AmazonIam/Errors/SetSecurityTokenServicePreferencesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, SetSecurityTokenServicePreferencesError&gt;&gt; SetSecurityTokenServicePreferencesAsResult(SetSecurityTokenServicePreferencesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task SimulateCustomPolicy(SimulateCustomPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Simulate how a set of IAM policies and optionally a resource-based policy works with a list of API operations and Amazon Web Services resources to determine the policies' effective permissions. The policies are provided as strings. The simulation does not perform the API operations; it only checks the authorization to determine if the simulated policies allow or deny the operations. You can simulate resources that don't exist in your account. If you want to simulate existing policies that are attached to an IAM user, group, or role, use SimulatePrincipalPolicy instead. Context keys are variables that are maintained by Amazon Web Services and its services and which provide details about the context of an API query request. You can use the Condition element of an IAM policy to evaluate context keys. To get the list of context keys that the policies require for correct simulation, use GetContextKeysForCustomPolicy. If the output is long, you can use MaxItems and Marker parameters to paginate the results. The IAM policy simulator evaluates statements in identity-based policies, service control policies (SCPs) including their condition keys and resource scoping, and the inputs that you

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.SimulateCustomPolicy(new SimulateCustomPolicyOperationRequest
    {
        Body = new ActionSimulateCustomPolicyRequest
        {
            PolicyInputList = ["some example string"],
            ActionNames = ["some example string"],
        },
    });
}
catch (ApiException<SimulateCustomPolicyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.SimulateCustomPolicyAsResult(new SimulateCustomPolicyOperationRequest
{
    Body = new ActionSimulateCustomPolicyRequest
    {
        PolicyInputList = ["some example string"],
        ActionNames = ["some example string"],
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SimulateCustomPolicyOperationRequest](src/AmazonIam/Requests/Operations/SimulateCustomPolicyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[SimulateCustomPolicyError](src/AmazonIam/Errors/SimulateCustomPolicyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, SimulateCustomPolicyError&gt;&gt; SimulateCustomPolicyAsResult(SimulateCustomPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task SimulatePrincipalPolicy(SimulatePrincipalPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Simulate how a set of IAM policies attached to an IAM entity works with a list of API operations and Amazon Web Services resources to determine the policies' effective permissions. The entity can be an IAM user, group, or role. If you specify a user, then the simulation also includes all of the policies that are attached to groups that the user belongs to. You can simulate resources that don't exist in your account. You can optionally include a list of one or more additional policies specified as strings to include in the simulation. If you want to simulate only policies specified as strings, use SimulateCustomPolicy instead. You can also optionally include one resource-based policy to be evaluated with each of the resources included in the simulation for IAM users only. The simulation does not perform the API operations; it only checks the authorization to determine if the simulated policies allow or deny the operations. For cross-account simulations, EvalDecisionDetails returns the decision for each policy type (identity-based policy, resource-based policy, and permissions boundary). This helps you identify which policy type is responsible for an allow or deny decision when polic

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.SimulatePrincipalPolicy(new SimulatePrincipalPolicyOperationRequest
    {
        Body = new ActionSimulatePrincipalPolicyRequest
        {
            PolicySourceArn = "some example string",
            ActionNames = ["some example string"],
        },
    });
}
catch (ApiException<SimulatePrincipalPolicyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.SimulatePrincipalPolicyAsResult(new SimulatePrincipalPolicyOperationRequest
{
    Body = new ActionSimulatePrincipalPolicyRequest
    {
        PolicySourceArn = "some example string",
        ActionNames = ["some example string"],
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SimulatePrincipalPolicyOperationRequest](src/AmazonIam/Requests/Operations/SimulatePrincipalPolicyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[SimulatePrincipalPolicyError](src/AmazonIam/Errors/SimulatePrincipalPolicyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, SimulatePrincipalPolicyError&gt;&gt; SimulatePrincipalPolicyAsResult(SimulatePrincipalPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; TagResource(TagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Attaches tags to a resource. Required permissions: rolesanywhere:TagResource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.TagResource(new TagResourceOperationRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<TagResourceError> ex)
{
    if (ex.Error.TryGetTooManyTagsException(out var error))
    {
        // TODO: Handle 'error' of type TooManyTagsException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.TagResourceAsResult(new TagResourceOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetTooManyTagsException(out var payload))
    {
        // TODO: Handle 'payload' of type TooManyTagsException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TagResourceOperationRequest](src/AmazonIam/Requests/Operations/TagResourceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[TagResourceError](src/AmazonIam/Errors/TagResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, TagResourceError&gt;&gt; TagResourceAsResult(TagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UntagResource(UntagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes tags from the resource. Required permissions: rolesanywhere:UntagResource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.UntagResource(new UntagResourceOperationRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UntagResourceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.UntagResourceAsResult(new UntagResourceOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UntagResourceOperationRequest](src/AmazonIam/Requests/Operations/UntagResourceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[UntagResourceError](src/AmazonIam/Errors/UntagResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, UntagResourceError&gt;&gt; UntagResourceAsResult(UntagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateAssumeRolePolicy(UpdateAssumeRolePolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the policy that grants an IAM entity permission to assume a role. This is typically referred to as the "role trust policy". For more information about roles, see Using roles to delegate permissions and federate identities.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.UpdateAssumeRolePolicy(new UpdateAssumeRolePolicyOperationRequest
    {
        Body = new ActionUpdateAssumeRolePolicyRequest
        {
            RoleName = "some example string",
            PolicyDocument = "some example string",
        },
    });
}
catch (ApiException<UpdateAssumeRolePolicyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.UpdateAssumeRolePolicyAsResult(new UpdateAssumeRolePolicyOperationRequest
{
    Body = new ActionUpdateAssumeRolePolicyRequest
    {
        RoleName = "some example string",
        PolicyDocument = "some example string",
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateAssumeRolePolicyOperationRequest](src/AmazonIam/Requests/Operations/UpdateAssumeRolePolicyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[UpdateAssumeRolePolicyError](src/AmazonIam/Errors/UpdateAssumeRolePolicyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UpdateAssumeRolePolicyError&gt;&gt; UpdateAssumeRolePolicyAsResult(UpdateAssumeRolePolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateOpenIdConnectProviderThumbprint(UpdateOpenIdConnectProviderThumbprintOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Replaces the existing list of server certificate thumbprints associated with an OpenID Connect (OIDC) provider resource object with a new list of thumbprints. The list that you pass with this operation completely replaces the existing list of thumbprints. (The lists are not merged.) Typically, you need to update a thumbprint only when the identity provider certificate changes, which occurs rarely. However, if the provider's certificate does change, any attempt to assume an IAM role that specifies the OIDC provider as a principal fails until the certificate thumbprint is updated. Amazon Web Services secures communication with OIDC identity providers (IdPs) using our library of trusted root certificate authorities (CAs) to verify the JSON Web Key Set (JWKS) endpoint's TLS certificate. If your OIDC IdP relies on a certificate that is not signed by one of these trusted CAs, only then we secure communication using the thumbprints set in the IdP's configuration. Trust for the OIDC provider is derived from the provider certificate and is validated by the thumbprint. Therefore, it is best to limit access to the UpdateOpenIDConnectProviderThumbprint operation to highly privileged users.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.UpdateOpenIdConnectProviderThumbprint(
        new UpdateOpenIdConnectProviderThumbprintOperationRequest
        {
            Body = new ActionUpdateOpenIdConnectProviderThumbprintRequest
            {
                OpenIdConnectProviderArn = "some example string",
                ThumbprintList = ["some example string"],
            },
        });
}
catch (ApiException<UpdateOpenIdConnectProviderThumbprintError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.UpdateOpenIdConnectProviderThumbprintAsResult(
    new UpdateOpenIdConnectProviderThumbprintOperationRequest
    {
        Body = new ActionUpdateOpenIdConnectProviderThumbprintRequest
        {
            OpenIdConnectProviderArn = "some example string",
            ThumbprintList = ["some example string"],
        },
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateOpenIdConnectProviderThumbprintOperationRequest](src/AmazonIam/Requests/Operations/UpdateOpenIdConnectProviderThumbprintOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[UpdateOpenIdConnectProviderThumbprintError](src/AmazonIam/Errors/UpdateOpenIdConnectProviderThumbprintError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UpdateOpenIdConnectProviderThumbprintError&gt;&gt; UpdateOpenIdConnectProviderThumbprintAsResult(UpdateOpenIdConnectProviderThumbprintOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateRoleDescription(UpdateRoleDescriptionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Use UpdateRole instead. Modifies only the description of a role. This operation performs the same function as the Description parameter in the UpdateRole operation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.UpdateRoleDescription(new UpdateRoleDescriptionOperationRequest
    {
        Body = new ActionUpdateRoleDescriptionRequest
        {
            RoleName = "some example string",
            Description = "some example string",
        },
    });
}
catch (ApiException<UpdateRoleDescriptionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.UpdateRoleDescriptionAsResult(new UpdateRoleDescriptionOperationRequest
{
    Body = new ActionUpdateRoleDescriptionRequest
    {
        RoleName = "some example string",
        Description = "some example string",
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateRoleDescriptionOperationRequest](src/AmazonIam/Requests/Operations/UpdateRoleDescriptionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[UpdateRoleDescriptionError](src/AmazonIam/Errors/UpdateRoleDescriptionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UpdateRoleDescriptionError&gt;&gt; UpdateRoleDescriptionAsResult(UpdateRoleDescriptionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UploadSshPublicKey(UploadSshPublicKeyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Uploads an SSH public key and associates it with the specified IAM user. The SSH public key uploaded by this operation can be used only for authenticating the associated IAM user to an CodeCommit repository. For more information about using SSH keys to authenticate to an CodeCommit repository, see Set up CodeCommit for SSH connections in the CodeCommit User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.UploadSshPublicKey(new UploadSshPublicKeyOperationRequest
    {
        Body = new ActionUploadSshPublicKeyRequest
        {
            UserName = "some example string",
            SshPublicKeyBody = "some example string",
        },
    });
}
catch (ApiException<UploadSshPublicKeyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.UploadSshPublicKeyAsResult(new UploadSshPublicKeyOperationRequest
{
    Body = new ActionUploadSshPublicKeyRequest
    {
        UserName = "some example string",
        SshPublicKeyBody = "some example string",
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UploadSshPublicKeyOperationRequest](src/AmazonIam/Requests/Operations/UploadSshPublicKeyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[UploadSshPublicKeyError](src/AmazonIam/Errors/UploadSshPublicKeyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UploadSshPublicKeyError&gt;&gt; UploadSshPublicKeyAsResult(UploadSshPublicKeyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UploadServerCertificate(UploadServerCertificateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Uploads a server certificate entity for the Amazon Web Services account. The server certificate entity includes a public key certificate, a private key, and an optional certificate chain, which should all be PEM-encoded. We recommend that you use Certificate Manager to provision, manage, and deploy your server certificates. With ACM you can request a certificate, deploy it to Amazon Web Services resources, and let ACM handle certificate renewals for you. Certificates provided by ACM are free. For more information about using ACM, see the Certificate Manager User Guide. For more information about working with server certificates, see Working with server certificates in the IAM User Guide. This topic includes a list of Amazon Web Services services that can use the server certificates that you manage with IAM. For information about the number of server certificates you can upload, see IAM and STS quotas in the IAM User Guide. Because the body of the public key certificate, private key, and the certificate chain can be large, you should use POST rather than GET when calling UploadServerCertificate. For information about setting up signatures and authorization through the API, see Signi

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.UploadServerCertificate(new UploadServerCertificateOperationRequest
    {
        Body = new ActionUploadServerCertificateRequest
        {
            ServerCertificateName = "some example string",
            CertificateBody = "some example string",
            PrivateKey = "some example string",
        },
    });
}
catch (ApiException<UploadServerCertificateError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.UploadServerCertificateAsResult(new UploadServerCertificateOperationRequest
{
    Body = new ActionUploadServerCertificateRequest
    {
        ServerCertificateName = "some example string",
        CertificateBody = "some example string",
        PrivateKey = "some example string",
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UploadServerCertificateOperationRequest](src/AmazonIam/Requests/Operations/UploadServerCertificateOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[UploadServerCertificateError](src/AmazonIam/Errors/UploadServerCertificateError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UploadServerCertificateError&gt;&gt; UploadServerCertificateAsResult(UploadServerCertificateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UploadSigningCertificate(UploadSigningCertificateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Uploads an X.509 signing certificate and associates it with the specified IAM user. Some Amazon Web Services services require you to use certificates to validate requests that are signed with a corresponding private key. When you upload the certificate, its default status is Active. For information about when you would use an X.509 signing certificate, see Managing server certificates in IAM in the IAM User Guide. If the UserName is not specified, the IAM user name is determined implicitly based on the Amazon Web Services access key ID used to sign the request. This operation works for access keys under the Amazon Web Services account. Consequently, you can use this operation to manage Amazon Web Services account root user credentials even if the Amazon Web Services account has no associated users. Because the body of an X.509 certificate can be large, you should use POST rather than GET when calling UploadSigningCertificate. For information about setting up signatures and authorization through the API, see Signing Amazon Web Services API requests in the Amazon Web Services General Reference. For general information about using the Query API with IAM, see Making query requests in t

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.UploadSigningCertificate(new UploadSigningCertificateOperationRequest
    {
        Body = new ActionUploadSigningCertificateRequest { CertificateBody = "some example string" },
    });
}
catch (ApiException<UploadSigningCertificateError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.UploadSigningCertificateAsResult(new UploadSigningCertificateOperationRequest
{
    Body = new ActionUploadSigningCertificateRequest { CertificateBody = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UploadSigningCertificateOperationRequest](src/AmazonIam/Requests/Operations/UploadSigningCertificateOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[UploadSigningCertificateError](src/AmazonIam/Errors/UploadSigningCertificateError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UploadSigningCertificateError&gt;&gt; UploadSigningCertificateAsResult(UploadSigningCertificateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Policies

> Source: [Policies](src/AmazonIam/Api/Policies.cs)

<details>
<summary><code>Task AttachRolePolicy(AttachRolePolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Attaches the specified managed policy to the specified IAM role. When you attach a managed policy to a role, the managed policy becomes part of the role's permission (access) policy. You cannot use a managed policy as the role's trust policy. The role's trust policy is created at the same time as the role, using CreateRole . You can update a role's trust policy using UpdateAssumerolePolicy . Use this operation to attach a managed policy to a role. To embed an inline policy in a role, use PutRolePolicy . For more information about policies, see Managed policies and inline policies in the IAM User Guide. As a best practice, you can validate your IAM policies. To learn more, see Validating IAM policies in the IAM User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Policies.AttachRolePolicy(new AttachRolePolicyOperationRequest
    {
        Body = new ActionAttachRolePolicyRequest
        {
            RoleName = "some example string",
            PolicyArn = "some example string",
        },
    });
}
catch (ApiException<AttachRolePolicyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Policies.AttachRolePolicyAsResult(new AttachRolePolicyOperationRequest
{
    Body = new ActionAttachRolePolicyRequest { RoleName = "some example string", PolicyArn = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AttachRolePolicyOperationRequest](src/AmazonIam/Requests/Policies/AttachRolePolicyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[AttachRolePolicyError](src/AmazonIam/Errors/AttachRolePolicyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, AttachRolePolicyError&gt;&gt; AttachRolePolicyAsResult(AttachRolePolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task AttachUserPolicy(AttachUserPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Attaches the specified managed policy to the specified user. You use this operation to attach a managed policy to a user. To embed an inline policy in a user, use PutUserPolicy . As a best practice, you can validate your IAM policies. To learn more, see Validating IAM policies in the IAM User Guide. For more information about policies, see Managed policies and inline policies in the IAM User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Policies.AttachUserPolicy(new AttachUserPolicyOperationRequest
    {
        Body = new ActionAttachUserPolicyRequest
        {
            UserName = "some example string",
            PolicyArn = "some example string",
        },
    });
}
catch (ApiException<AttachUserPolicyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Policies.AttachUserPolicyAsResult(new AttachUserPolicyOperationRequest
{
    Body = new ActionAttachUserPolicyRequest { UserName = "some example string", PolicyArn = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AttachUserPolicyOperationRequest](src/AmazonIam/Requests/Policies/AttachUserPolicyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[AttachUserPolicyError](src/AmazonIam/Errors/AttachUserPolicyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, AttachUserPolicyError&gt;&gt; AttachUserPolicyAsResult(AttachUserPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreatePolicy(CreatePolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new managed policy for your Amazon Web Services account. This operation creates a policy version with a version identifier of v1 and sets v1 as the policy's default version. For more information about policy versions, see Versioning for managed policies in the IAM User Guide. As a best practice, you can validate your IAM policies. To learn more, see Validating IAM policies in the IAM User Guide. For more information about managed policies in general, see Managed policies and inline policies in the IAM User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Policies.CreatePolicy(new CreatePolicyOperationRequest
    {
        Body = new ActionCreatePolicyRequest
        {
            PolicyName = "some example string",
            PolicyDocument = "some example string",
        },
    });
}
catch (ApiException<CreatePolicyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Policies.CreatePolicyAsResult(new CreatePolicyOperationRequest
{
    Body = new ActionCreatePolicyRequest { PolicyName = "some example string", PolicyDocument = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreatePolicyOperationRequest](src/AmazonIam/Requests/Policies/CreatePolicyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[CreatePolicyError](src/AmazonIam/Errors/CreatePolicyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreatePolicyError&gt;&gt; CreatePolicyAsResult(CreatePolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeletePolicy(DeletePolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified managed policy. Before you can delete a managed policy, you must first detach the policy from all users, groups, and roles that it is attached to. In addition, you must delete all the policy's versions. The following steps describe the process for deleting a managed policy: Detach the policy from all users, groups, and roles that the policy is attached to, using DetachUserPolicy, DetachGroupPolicy, or DetachRolePolicy. To list all the users, groups, and roles that a policy is attached to, use ListEntitiesForPolicy. Delete all versions of the policy using DeletePolicyVersion. To list the policy's versions, use ListPolicyVersions. You cannot use DeletePolicyVersion to delete the version that is marked as the default version. You delete the policy's default version in the next step of the process. Delete the policy (this automatically deletes the policy's default version) using this operation. For information about managed policies, see Managed policies and inline policies in the IAM User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Policies.DeletePolicy(new DeletePolicyOperationRequest
    {
        Body = new ActionDeletePolicyRequest { PolicyArn = "some example string" },
    });
}
catch (ApiException<DeletePolicyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Policies.DeletePolicyAsResult(new DeletePolicyOperationRequest
{
    Body = new ActionDeletePolicyRequest { PolicyArn = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeletePolicyOperationRequest](src/AmazonIam/Requests/Policies/DeletePolicyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[DeletePolicyError](src/AmazonIam/Errors/DeletePolicyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeletePolicyError&gt;&gt; DeletePolicyAsResult(DeletePolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DetachRolePolicy(DetachRolePolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes the specified managed policy from the specified role. A role can also have inline policies embedded with it. To delete an inline policy, use DeleteRolePolicy. For information about policies, see Managed policies and inline policies in the IAM User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Policies.DetachRolePolicy(new DetachRolePolicyOperationRequest
    {
        Body = new ActionDetachRolePolicyRequest
        {
            RoleName = "some example string",
            PolicyArn = "some example string",
        },
    });
}
catch (ApiException<DetachRolePolicyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Policies.DetachRolePolicyAsResult(new DetachRolePolicyOperationRequest
{
    Body = new ActionDetachRolePolicyRequest { RoleName = "some example string", PolicyArn = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DetachRolePolicyOperationRequest](src/AmazonIam/Requests/Policies/DetachRolePolicyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[DetachRolePolicyError](src/AmazonIam/Errors/DetachRolePolicyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DetachRolePolicyError&gt;&gt; DetachRolePolicyAsResult(DetachRolePolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DetachUserPolicy(DetachUserPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes the specified managed policy from the specified user. A user can also have inline policies embedded with it. To delete an inline policy, use DeleteUserPolicy. For information about policies, see Managed policies and inline policies in the IAM User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Policies.DetachUserPolicy(new DetachUserPolicyOperationRequest
    {
        Body = new ActionDetachUserPolicyRequest
        {
            UserName = "some example string",
            PolicyArn = "some example string",
        },
    });
}
catch (ApiException<DetachUserPolicyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Policies.DetachUserPolicyAsResult(new DetachUserPolicyOperationRequest
{
    Body = new ActionDetachUserPolicyRequest { UserName = "some example string", PolicyArn = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DetachUserPolicyOperationRequest](src/AmazonIam/Requests/Policies/DetachUserPolicyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[DetachUserPolicyError](src/AmazonIam/Errors/DetachUserPolicyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DetachUserPolicyError&gt;&gt; DetachUserPolicyAsResult(DetachUserPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetPolicy(GetPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about the specified managed policy, including the policy's default version and the total number of IAM users, groups, and roles to which the policy is attached. To retrieve the list of the specific users, groups, and roles that the policy is attached to, use ListEntitiesForPolicy. This operation returns metadata about the policy. To retrieve the actual policy document for a specific version of the policy, use GetPolicyVersion. This operation retrieves information about managed policies. To retrieve information about an inline policy that is embedded with an IAM user, group, or role, use GetUserPolicy, GetGroupPolicy, or GetRolePolicy. For more information about policies, see Managed policies and inline policies in the IAM User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Policies.GetPolicy(new GetPolicyOperationRequest
    {
        Body = new ActionGetPolicyRequest { PolicyArn = "some example string" },
    });
}
catch (ApiException<GetPolicyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Policies.GetPolicyAsResult(new GetPolicyOperationRequest
{
    Body = new ActionGetPolicyRequest { PolicyArn = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetPolicyOperationRequest](src/AmazonIam/Requests/Policies/GetPolicyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[GetPolicyError](src/AmazonIam/Errors/GetPolicyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetPolicyError&gt;&gt; GetPolicyAsResult(GetPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListPolicies(ListPoliciesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all the managed policies that are available in your Amazon Web Services account, including your own customer-defined managed policies and all Amazon Web Services managed policies. You can filter the list of policies that is returned using the optional OnlyAttached, Scope, and PathPrefix parameters. For example, to list only the customer managed policies in your Amazon Web Services account, set Scope to Local. To list only Amazon Web Services managed policies, set Scope to AWS. You can paginate the results using the MaxItems and Marker parameters. For more information about managed policies, see Managed policies and inline policies in the IAM User Guide. IAM resource-listing operations return a subset of the available attributes for the resource. For example, this operation does not return tags, even though they are an attribute of the returned object. To view all of the information for a customer manged policy, see GetPolicy.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Policies.ListPolicies(new ListPoliciesOperationRequest { Body = new ActionListPoliciesRequest() });
}
catch (ApiException<ListPoliciesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Policies.ListPoliciesAsResult(new ListPoliciesOperationRequest
{
    Body = new ActionListPoliciesRequest(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListPoliciesOperationRequest](src/AmazonIam/Requests/Policies/ListPoliciesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[ListPoliciesError](src/AmazonIam/Errors/ListPoliciesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListPoliciesError&gt;&gt; ListPoliciesAsResult(ListPoliciesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task TagPolicy(TagPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds one or more tags to an IAM customer managed policy. If a tag with the same key name already exists, then that tag is overwritten with the new value. A tag consists of a key name and an associated value. By assigning tags to your resources, you can do the following: Administrative grouping and discovery - Attach tags to resources to aid in organization and search. For example, you could search for all resources with the key name Project and the value MyImportantProject. Or search for all resources with the key name Cost Center and the value 41200. Access control - Include tags in IAM user-based and resource-based policies. You can use tags to restrict access to only an IAM customer managed policy that has a specified tag attached. For examples of policies that show how to use tags to control access, see Control access using IAM tags in the IAM User Guide. If any one of the tags is invalid or if you exceed the allowed maximum number of tags, then the entire request fails and the resource is not created. For more information about tagging, see Tagging IAM resources in the IAM User Guide. Amazon Web Services always interprets the tag Value as a single string. If you need to store

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Policies.TagPolicy(new TagPolicyOperationRequest
    {
        Body = new ActionTagPolicyRequest
        {
            PolicyArn = "some example string",
            Tags = [new Tag { Key = "some example string", Value = "some example string" }],
        },
    });
}
catch (ApiException<TagPolicyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Policies.TagPolicyAsResult(new TagPolicyOperationRequest
{
    Body = new ActionTagPolicyRequest
    {
        PolicyArn = "some example string",
        Tags = [new Tag { Key = "some example string", Value = "some example string" }],
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TagPolicyOperationRequest](src/AmazonIam/Requests/Policies/TagPolicyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[TagPolicyError](src/AmazonIam/Errors/TagPolicyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, TagPolicyError&gt;&gt; TagPolicyAsResult(TagPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UntagPolicy(UntagPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes the specified tags from the customer managed policy. For more information about tagging, see Tagging IAM resources in the IAM User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Policies.UntagPolicy(new UntagPolicyOperationRequest
    {
        Body = new ActionUntagPolicyRequest { PolicyArn = "some example string", TagKeys = ["some example string"] },
    });
}
catch (ApiException<UntagPolicyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Policies.UntagPolicyAsResult(new UntagPolicyOperationRequest
{
    Body = new ActionUntagPolicyRequest { PolicyArn = "some example string", TagKeys = ["some example string"] },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UntagPolicyOperationRequest](src/AmazonIam/Requests/Policies/UntagPolicyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[UntagPolicyError](src/AmazonIam/Errors/UntagPolicyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UntagPolicyError&gt;&gt; UntagPolicyAsResult(UntagPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## PolicyVersionApi

> Source: [PolicyVersionApi](src/AmazonIam/Api/PolicyVersionApi.cs)

<details>
<summary><code>Task CreatePolicyVersion(CreatePolicyVersionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new version of the specified managed policy. To update a managed policy, you create a new policy version. A managed policy can have up to five versions. If the policy has five versions, you must delete an existing version using DeletePolicyVersion before you create a new version. Optionally, you can set the new version as the policy's default version. The default version is the version that is in effect for the IAM users, groups, and roles to which the policy is attached. For more information about managed policy versions, see Versioning for managed policies in the IAM User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.PolicyVersionApi.CreatePolicyVersion(new CreatePolicyVersionOperationRequest
    {
        Body = new ActionCreatePolicyVersionRequest
        {
            PolicyArn = "some example string",
            PolicyDocument = "some example string",
        },
    });
}
catch (ApiException<CreatePolicyVersionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.PolicyVersionApi.CreatePolicyVersionAsResult(new CreatePolicyVersionOperationRequest
{
    Body = new ActionCreatePolicyVersionRequest
    {
        PolicyArn = "some example string",
        PolicyDocument = "some example string",
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreatePolicyVersionOperationRequest](src/AmazonIam/Requests/PolicyVersionApi/CreatePolicyVersionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[CreatePolicyVersionError](src/AmazonIam/Errors/CreatePolicyVersionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreatePolicyVersionError&gt;&gt; CreatePolicyVersionAsResult(CreatePolicyVersionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeletePolicyVersion(DeletePolicyVersionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified version from the specified managed policy. You cannot delete the default version from a policy using this operation. To delete the default version from a policy, use DeletePolicy. To find out which version of a policy is marked as the default version, use ListPolicyVersions. For information about versions for managed policies, see Versioning for managed policies in the IAM User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.PolicyVersionApi.DeletePolicyVersion(new DeletePolicyVersionOperationRequest
    {
        Body = new ActionDeletePolicyVersionRequest
        {
            PolicyArn = "some example string",
            VersionId = "some example string",
        },
    });
}
catch (ApiException<DeletePolicyVersionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.PolicyVersionApi.DeletePolicyVersionAsResult(new DeletePolicyVersionOperationRequest
{
    Body = new ActionDeletePolicyVersionRequest
    {
        PolicyArn = "some example string",
        VersionId = "some example string",
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeletePolicyVersionOperationRequest](src/AmazonIam/Requests/PolicyVersionApi/DeletePolicyVersionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[DeletePolicyVersionError](src/AmazonIam/Errors/DeletePolicyVersionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeletePolicyVersionError&gt;&gt; DeletePolicyVersionAsResult(DeletePolicyVersionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetPolicyVersion(GetPolicyVersionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about the specified version of the specified managed policy, including the policy document. Policies returned by this operation are URL-encoded compliant with RFC 3986. You can use a URL decoding method to convert the policy back to plain JSON text. For example, if you use Java, you can use the decode method of the java.net.URLDecoder utility class in the Java SDK. Other languages and SDKs provide similar functionality, and some SDKs do this decoding automatically. To list the available versions for a policy, use ListPolicyVersions. This operation retrieves information about managed policies. To retrieve information about an inline policy that is embedded in a user, group, or role, use GetUserPolicy, GetGroupPolicy, or GetRolePolicy. For more information about the types of policies, see Managed policies and inline policies in the IAM User Guide. For more information about managed policy versions, see Versioning for managed policies in the IAM User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.PolicyVersionApi.GetPolicyVersion(new GetPolicyVersionOperationRequest
    {
        Body = new ActionGetPolicyVersionRequest
        {
            PolicyArn = "some example string",
            VersionId = "some example string",
        },
    });
}
catch (ApiException<GetPolicyVersionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.PolicyVersionApi.GetPolicyVersionAsResult(new GetPolicyVersionOperationRequest
{
    Body = new ActionGetPolicyVersionRequest { PolicyArn = "some example string", VersionId = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetPolicyVersionOperationRequest](src/AmazonIam/Requests/PolicyVersionApi/GetPolicyVersionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[GetPolicyVersionError](src/AmazonIam/Errors/GetPolicyVersionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetPolicyVersionError&gt;&gt; GetPolicyVersionAsResult(GetPolicyVersionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListPolicyVersions(ListPolicyVersionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists information about the versions of the specified managed policy, including the version that is currently set as the policy's default version. For more information about managed policies, see Managed policies and inline policies in the IAM User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.PolicyVersionApi.ListPolicyVersions(new ListPolicyVersionsOperationRequest
    {
        Body = new ActionListPolicyVersionsRequest { PolicyArn = "some example string" },
    });
}
catch (ApiException<ListPolicyVersionsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.PolicyVersionApi.ListPolicyVersionsAsResult(new ListPolicyVersionsOperationRequest
{
    Body = new ActionListPolicyVersionsRequest { PolicyArn = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListPolicyVersionsOperationRequest](src/AmazonIam/Requests/PolicyVersionApi/ListPolicyVersionsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[ListPolicyVersionsError](src/AmazonIam/Errors/ListPolicyVersionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListPolicyVersionsError&gt;&gt; ListPolicyVersionsAsResult(ListPolicyVersionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Profile

> Source: [Profile](src/AmazonIam/Api/Profile.cs)

<details>
<summary><code>Task&lt;ProfileDetailResponse&gt; CreateProfile2(CreateProfile2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a profile, a list of the roles that Roles Anywhere service is trusted to assume. You use profiles to intersect permissions with IAM managed policies. Required permissions: rolesanywhere:CreateProfile.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Profile.CreateProfile2(new CreateProfile2Request());
    // TODO: Handle 'response' of type ProfileDetailResponse
}
catch (ApiException<CreateProfile2Error> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Profile.CreateProfile2AsResult(new CreateProfile2Request());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ProfileDetailResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateProfile2Request](src/AmazonIam/Requests/Profile/CreateProfile2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ProfileDetailResponse](src/AmazonIam/Models/ProfileDetailResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[CreateProfile2Error](src/AmazonIam/Errors/CreateProfile2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ProfileDetailResponse, CreateProfile2Error&gt;&gt; CreateProfile2AsResult(CreateProfile2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ProfileDetailResponse&gt; DeleteProfile(DeleteProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a profile. Required permissions: rolesanywhere:DeleteProfile.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Profile.DeleteProfile(new DeleteProfileRequest { ProfileId = "some example string" });
    // TODO: Handle 'response' of type ProfileDetailResponse
}
catch (ApiException<DeleteProfileError> ex)
{
    if (ex.Error.TryGetAccessDeniedException(out var error))
    {
        // TODO: Handle 'error' of type AccessDeniedException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Profile.DeleteProfileAsResult(new DeleteProfileRequest { ProfileId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ProfileDetailResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetAccessDeniedException(out var payload))
    {
        // TODO: Handle 'payload' of type AccessDeniedException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteProfileRequest](src/AmazonIam/Requests/Profile/DeleteProfileRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ProfileDetailResponse](src/AmazonIam/Models/ProfileDetailResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[DeleteProfileError](src/AmazonIam/Errors/DeleteProfileError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ProfileDetailResponse, DeleteProfileError&gt;&gt; DeleteProfileAsResult(DeleteProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ProfileDetailResponse&gt; GetProfile(GetProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets a profile. Required permissions: rolesanywhere:GetProfile.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Profile.GetProfile(new GetProfileRequest { ProfileId = "some example string" });
    // TODO: Handle 'response' of type ProfileDetailResponse
}
catch (ApiException<GetProfileError> ex)
{
    if (ex.Error.TryGetAccessDeniedException(out var error))
    {
        // TODO: Handle 'error' of type AccessDeniedException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Profile.GetProfileAsResult(new GetProfileRequest { ProfileId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ProfileDetailResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetAccessDeniedException(out var payload))
    {
        // TODO: Handle 'payload' of type AccessDeniedException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetProfileRequest](src/AmazonIam/Requests/Profile/GetProfileRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ProfileDetailResponse](src/AmazonIam/Models/ProfileDetailResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[GetProfileError](src/AmazonIam/Errors/GetProfileError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ProfileDetailResponse, GetProfileError&gt;&gt; GetProfileAsResult(GetProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListProfilesResponse&gt; ListProfiles2(ListProfiles2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all profiles in the authenticated account and Amazon Web Services Region. Required permissions: rolesanywhere:ListProfiles.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Profile.ListProfiles2(new ListProfiles2Request());
    // TODO: Handle 'response' of type ListProfilesResponse
}
catch (ApiException<ListProfiles2Error> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Profile.ListProfiles2AsResult(new ListProfiles2Request());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListProfilesResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListProfiles2Request](src/AmazonIam/Requests/Profile/ListProfiles2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListProfilesResponse](src/AmazonIam/Models/ListProfilesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[ListProfiles2Error](src/AmazonIam/Errors/ListProfiles2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListProfilesResponse, ListProfiles2Error&gt;&gt; ListProfiles2AsResult(ListProfiles2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ProfileDetailResponse&gt; UpdateProfile(UpdateProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a profile, a list of the roles that IAM Roles Anywhere service is trusted to assume. You use profiles to intersect permissions with IAM managed policies. Required permissions: rolesanywhere:UpdateProfile.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Profile.UpdateProfile(new UpdateProfileRequest { ProfileId = "some example string" });
    // TODO: Handle 'response' of type ProfileDetailResponse
}
catch (ApiException<UpdateProfileError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Profile.UpdateProfileAsResult(new UpdateProfileRequest { ProfileId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ProfileDetailResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateProfileRequest](src/AmazonIam/Requests/Profile/UpdateProfileRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ProfileDetailResponse](src/AmazonIam/Models/ProfileDetailResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[UpdateProfileError](src/AmazonIam/Errors/UpdateProfileError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ProfileDetailResponse, UpdateProfileError&gt;&gt; UpdateProfileAsResult(UpdateProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## RolePolicy

> Source: [RolePolicy](src/AmazonIam/Api/RolePolicy.cs)

<details>
<summary><code>Task AttachRolePolicy2(AttachRolePolicy2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Attaches the specified managed policy to the specified IAM role. When you attach a managed policy to a role, the managed policy becomes part of the role's permission (access) policy. You cannot use a managed policy as the role's trust policy. The role's trust policy is created at the same time as the role, using CreateRole . You can update a role's trust policy using UpdateAssumerolePolicy . Use this operation to attach a managed policy to a role. To embed an inline policy in a role, use PutRolePolicy . For more information about policies, see Managed policies and inline policies in the IAM User Guide. As a best practice, you can validate your IAM policies. To learn more, see Validating IAM policies in the IAM User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.RolePolicy.AttachRolePolicy2(new AttachRolePolicy2Request
    {
        Body = new ActionAttachRolePolicyRequest
        {
            RoleName = "some example string",
            PolicyArn = "some example string",
        },
    });
}
catch (ApiException<AttachRolePolicy2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.RolePolicy.AttachRolePolicy2AsResult(new AttachRolePolicy2Request
{
    Body = new ActionAttachRolePolicyRequest { RoleName = "some example string", PolicyArn = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AttachRolePolicy2Request](src/AmazonIam/Requests/RolePolicy/AttachRolePolicy2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[AttachRolePolicy2Error](src/AmazonIam/Errors/AttachRolePolicy2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, AttachRolePolicy2Error&gt;&gt; AttachRolePolicy2AsResult(AttachRolePolicy2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteRolePolicy(DeleteRolePolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified inline policy that is embedded in the specified IAM role. A role can also have managed policies attached to it. To detach a managed policy from a role, use DetachRolePolicy. For more information about policies, refer to Managed policies and inline policies in the IAM User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.RolePolicy.DeleteRolePolicy(new DeleteRolePolicyOperationRequest
    {
        Body = new ActionDeleteRolePolicyRequest
        {
            RoleName = "some example string",
            PolicyName = "some example string",
        },
    });
}
catch (ApiException<DeleteRolePolicyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.RolePolicy.DeleteRolePolicyAsResult(new DeleteRolePolicyOperationRequest
{
    Body = new ActionDeleteRolePolicyRequest { RoleName = "some example string", PolicyName = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteRolePolicyOperationRequest](src/AmazonIam/Requests/RolePolicy/DeleteRolePolicyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[DeleteRolePolicyError](src/AmazonIam/Errors/DeleteRolePolicyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteRolePolicyError&gt;&gt; DeleteRolePolicyAsResult(DeleteRolePolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DetachRolePolicy2(DetachRolePolicy2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes the specified managed policy from the specified role. A role can also have inline policies embedded with it. To delete an inline policy, use DeleteRolePolicy. For information about policies, see Managed policies and inline policies in the IAM User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.RolePolicy.DetachRolePolicy2(new DetachRolePolicy2Request
    {
        Body = new ActionDetachRolePolicyRequest
        {
            RoleName = "some example string",
            PolicyArn = "some example string",
        },
    });
}
catch (ApiException<DetachRolePolicy2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.RolePolicy.DetachRolePolicy2AsResult(new DetachRolePolicy2Request
{
    Body = new ActionDetachRolePolicyRequest { RoleName = "some example string", PolicyArn = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DetachRolePolicy2Request](src/AmazonIam/Requests/RolePolicy/DetachRolePolicy2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[DetachRolePolicy2Error](src/AmazonIam/Errors/DetachRolePolicy2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DetachRolePolicy2Error&gt;&gt; DetachRolePolicy2AsResult(DetachRolePolicy2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetRolePolicy(GetRolePolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the specified inline policy document that is embedded with the specified IAM role. Policies returned by this operation are URL-encoded compliant with RFC 3986. You can use a URL decoding method to convert the policy back to plain JSON text. For example, if you use Java, you can use the decode method of the java.net.URLDecoder utility class in the Java SDK. Other languages and SDKs provide similar functionality, and some SDKs do this decoding automatically. An IAM role can also have managed policies attached to it. To retrieve a managed policy document that is attached to a role, use GetPolicy to determine the policy's default version, then use GetPolicyVersion to retrieve the policy document. For more information about policies, see Managed policies and inline policies in the IAM User Guide. For more information about roles, see IAM roles in the IAM User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.RolePolicy.GetRolePolicy(new GetRolePolicyOperationRequest
    {
        Body = new ActionGetRolePolicyRequest { RoleName = "some example string", PolicyName = "some example string" },
    });
}
catch (ApiException<GetRolePolicyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.RolePolicy.GetRolePolicyAsResult(new GetRolePolicyOperationRequest
{
    Body = new ActionGetRolePolicyRequest { RoleName = "some example string", PolicyName = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetRolePolicyOperationRequest](src/AmazonIam/Requests/RolePolicy/GetRolePolicyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[GetRolePolicyError](src/AmazonIam/Errors/GetRolePolicyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetRolePolicyError&gt;&gt; GetRolePolicyAsResult(GetRolePolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListRolePolicies(ListRolePoliciesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the names of the inline policies that are embedded in the specified IAM role. An IAM role can also have managed policies attached to it. To list the managed policies that are attached to a role, use ListAttachedRolePolicies. For more information about policies, see Managed policies and inline policies in the IAM User Guide. You can paginate the results using the MaxItems and Marker parameters. If there are no inline policies embedded with the specified role, the operation returns an empty list.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.RolePolicy.ListRolePolicies(new ListRolePoliciesOperationRequest
    {
        Body = new ActionListRolePoliciesRequest { RoleName = "some example string" },
    });
}
catch (ApiException<ListRolePoliciesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.RolePolicy.ListRolePoliciesAsResult(new ListRolePoliciesOperationRequest
{
    Body = new ActionListRolePoliciesRequest { RoleName = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListRolePoliciesOperationRequest](src/AmazonIam/Requests/RolePolicy/ListRolePoliciesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[ListRolePoliciesError](src/AmazonIam/Errors/ListRolePoliciesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListRolePoliciesError&gt;&gt; ListRolePoliciesAsResult(ListRolePoliciesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutRolePolicy(PutRolePolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds or updates an inline policy document that is embedded in the specified IAM role. When you embed an inline policy in a role, the inline policy is used as part of the role's access (permissions) policy. The role's trust policy is created at the same time as the role, using CreateRole . You can update a role's trust policy using UpdateAssumeRolePolicy . For more information about roles, see IAM roles in the IAM User Guide. A role can also have a managed policy attached to it. To attach a managed policy to a role, use AttachRolePolicy . To create a new managed policy, use CreatePolicy . For information about policies, see Managed policies and inline policies in the IAM User Guide. For information about the maximum number of inline policies that you can embed with a role, see IAM and STS quotas in the IAM User Guide. Because policy documents can be large, you should use POST rather than GET when calling PutRolePolicy. For general information about using the Query API with IAM, see Making query requests in the IAM User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.RolePolicy.PutRolePolicy(new PutRolePolicyOperationRequest
    {
        Body = new ActionPutRolePolicyRequest
        {
            RoleName = "some example string",
            PolicyName = "some example string",
            PolicyDocument = "some example string",
        },
    });
}
catch (ApiException<PutRolePolicyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.RolePolicy.PutRolePolicyAsResult(new PutRolePolicyOperationRequest
{
    Body = new ActionPutRolePolicyRequest
    {
        RoleName = "some example string",
        PolicyName = "some example string",
        PolicyDocument = "some example string",
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutRolePolicyOperationRequest](src/AmazonIam/Requests/RolePolicy/PutRolePolicyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[PutRolePolicyError](src/AmazonIam/Errors/PutRolePolicyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, PutRolePolicyError&gt;&gt; PutRolePolicyAsResult(PutRolePolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Roles

> Source: [Roles](src/AmazonIam/Api/Roles.cs)

<details>
<summary><code>Task AddRoleToInstanceProfile(AddRoleToInstanceProfileOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds the specified IAM role to the specified instance profile. An instance profile can contain only one role, and this quota cannot be increased. You can remove the existing role and then add a different role to an instance profile. You must then wait for the change to appear across all of Amazon Web Services because of eventual consistency. To force the change, you must disassociate the instance profile and then associate the instance profile, or you can stop your instance and then restart it. The caller of this operation must be granted the PassRole permission on the IAM role by a permissions policy. When using the iam:AssociatedResourceArn condition in a policy to restrict the PassRole IAM action, special considerations apply if the policy is intended to define access for the AddRoleToInstanceProfile action. In this case, you cannot specify a Region or instance ID in the EC2 instance ARN. The ARN value must be arn:aws:ec2:*:CallerAccountId:instance/*. Using any other ARN value may lead to unexpected evaluation results. For more information about roles, see IAM roles in the IAM User Guide. For more information about instance profiles, see Using instance profiles in the IAM User G

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Roles.AddRoleToInstanceProfile(new AddRoleToInstanceProfileOperationRequest
    {
        Body = new ActionAddRoleToInstanceProfileRequest
        {
            InstanceProfileName = "some example string",
            RoleName = "some example string",
        },
    });
}
catch (ApiException<AddRoleToInstanceProfileError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Roles.AddRoleToInstanceProfileAsResult(new AddRoleToInstanceProfileOperationRequest
{
    Body = new ActionAddRoleToInstanceProfileRequest
    {
        InstanceProfileName = "some example string",
        RoleName = "some example string",
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AddRoleToInstanceProfileOperationRequest](src/AmazonIam/Requests/Roles/AddRoleToInstanceProfileOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[AddRoleToInstanceProfileError](src/AmazonIam/Errors/AddRoleToInstanceProfileError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, AddRoleToInstanceProfileError&gt;&gt; AddRoleToInstanceProfileAsResult(AddRoleToInstanceProfileOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task AssumeRole2(AssumeRole2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a set of temporary security credentials that you can use to access Amazon Web Services resources. These temporary credentials consist of an access key ID, a secret access key, and a security token. Typically, you use AssumeRole within your account or for cross-account access. For a comparison of AssumeRole with other API operations that produce temporary credentials, see Requesting Temporary Security Credentials and Compare STS credentials in the IAM User Guide. Permissions The temporary security credentials created by AssumeRole can be used to make API calls to any Amazon Web Services service with the following exception: You cannot call the Amazon Web Services STS GetFederationToken or GetSessionToken API operations. (Optional) You can pass inline or managed session policies to this operation. You can pass a single JSON policy document to use as an inline session policy. You can also specify up to 10 managed policy Amazon Resource Names (ARNs) to use as managed session policies. The plaintext that you use for both inline and managed session policies can't exceed 2,048 characters. Passing policies to this operation returns new temporary credentials. The resulting session's

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Roles.AssumeRole2(new AssumeRole2Request
    {
        Body = new ActionAssumeRoleRequest { RoleArn = "some example string", RoleSessionName = "some example string" },
    });
}
catch (ApiException<AssumeRole2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Roles.AssumeRole2AsResult(new AssumeRole2Request
{
    Body = new ActionAssumeRoleRequest { RoleArn = "some example string", RoleSessionName = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AssumeRole2Request](src/AmazonIam/Requests/Roles/AssumeRole2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[AssumeRole2Error](src/AmazonIam/Errors/AssumeRole2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, AssumeRole2Error&gt;&gt; AssumeRole2AsResult(AssumeRole2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateRole(CreateRoleOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new role for your Amazon Web Services account. For more information about roles, see IAM roles in the IAM User Guide. For information about quotas for role names and the number of roles you can create, see IAM and STS quotas in the IAM User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Roles.CreateRole(new CreateRoleOperationRequest
    {
        Body = new ActionCreateRoleRequest
        {
            RoleName = "some example string",
            AssumeRolePolicyDocument = "some example string",
        },
    });
}
catch (ApiException<CreateRoleError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Roles.CreateRoleAsResult(new CreateRoleOperationRequest
{
    Body = new ActionCreateRoleRequest
    {
        RoleName = "some example string",
        AssumeRolePolicyDocument = "some example string",
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateRoleOperationRequest](src/AmazonIam/Requests/Roles/CreateRoleOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[CreateRoleError](src/AmazonIam/Errors/CreateRoleError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateRoleError&gt;&gt; CreateRoleAsResult(CreateRoleOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteRole(DeleteRoleOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified role. Unlike the Amazon Web Services Management Console, when you delete a role programmatically, you must delete the items attached to the role manually, or the deletion fails. For more information, see Deleting an IAM role. Before attempting to delete a role, remove the following attached items: Inline policies (DeleteRolePolicy) Attached managed policies (DetachRolePolicy) Instance profile (RemoveRoleFromInstanceProfile) Optional – Delete instance profile after detaching from role for resource clean up (DeleteInstanceProfile) Make sure that you do not have any Amazon EC2 instances running with the role you are about to delete. Deleting a role or instance profile that is associated with a running instance will break any applications running on the instance.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Roles.DeleteRole(new DeleteRoleOperationRequest
    {
        Body = new ActionDeleteRoleRequest { RoleName = "some example string" },
    });
}
catch (ApiException<DeleteRoleError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Roles.DeleteRoleAsResult(new DeleteRoleOperationRequest
{
    Body = new ActionDeleteRoleRequest { RoleName = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteRoleOperationRequest](src/AmazonIam/Requests/Roles/DeleteRoleOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[DeleteRoleError](src/AmazonIam/Errors/DeleteRoleError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteRoleError&gt;&gt; DeleteRoleAsResult(DeleteRoleOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetRole(GetRoleOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about the specified role, including the role's path, GUID, ARN, and the role's trust policy that grants permission to assume the role. For more information about roles, see IAM roles in the IAM User Guide. Policies returned by this operation are URL-encoded compliant with RFC 3986. You can use a URL decoding method to convert the policy back to plain JSON text. For example, if you use Java, you can use the decode method of the java.net.URLDecoder utility class in the Java SDK. Other languages and SDKs provide similar functionality, and some SDKs do this decoding automatically.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Roles.GetRole(new GetRoleOperationRequest
    {
        Body = new ActionGetRoleRequest { RoleName = "some example string" },
    });
}
catch (ApiException<GetRoleError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Roles.GetRoleAsResult(new GetRoleOperationRequest
{
    Body = new ActionGetRoleRequest { RoleName = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetRoleOperationRequest](src/AmazonIam/Requests/Roles/GetRoleOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[GetRoleError](src/AmazonIam/Errors/GetRoleError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetRoleError&gt;&gt; GetRoleAsResult(GetRoleOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListRoles(ListRolesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the IAM roles that have the specified path prefix. If there are none, the operation returns an empty list. For more information about roles, see IAM roles in the IAM User Guide. IAM resource-listing operations return a subset of the available attributes for the resource. This operation does not return the following attributes, even though they are an attribute of the returned object: PermissionsBoundary RoleLastUsed Tags To view all of the information for a role, see GetRole. You can paginate the results using the MaxItems and Marker parameters.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Roles.ListRoles(new ListRolesOperationRequest { Body = new ActionListRolesRequest() });
}
catch (ApiException<ListRolesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Roles.ListRolesAsResult(new ListRolesOperationRequest
{
    Body = new ActionListRolesRequest(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListRolesOperationRequest](src/AmazonIam/Requests/Roles/ListRolesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[ListRolesError](src/AmazonIam/Errors/ListRolesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListRolesError&gt;&gt; ListRolesAsResult(ListRolesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RemoveRoleFromInstanceProfile(RemoveRoleFromInstanceProfileOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes the specified IAM role from the specified Amazon EC2 instance profile. Make sure that you do not have any Amazon EC2 instances running with the role you are about to remove from the instance profile. Removing a role from an instance profile that is associated with a running instance might break any applications running on the instance. For more information about roles, see IAM roles in the IAM User Guide. For more information about instance profiles, see Using instance profiles in the IAM User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Roles.RemoveRoleFromInstanceProfile(new RemoveRoleFromInstanceProfileOperationRequest
    {
        Body = new ActionRemoveRoleFromInstanceProfileRequest
        {
            InstanceProfileName = "some example string",
            RoleName = "some example string",
        },
    });
}
catch (ApiException<RemoveRoleFromInstanceProfileError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Roles.RemoveRoleFromInstanceProfileAsResult(new RemoveRoleFromInstanceProfileOperationRequest
{
    Body = new ActionRemoveRoleFromInstanceProfileRequest
    {
        InstanceProfileName = "some example string",
        RoleName = "some example string",
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RemoveRoleFromInstanceProfileOperationRequest](src/AmazonIam/Requests/Roles/RemoveRoleFromInstanceProfileOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[RemoveRoleFromInstanceProfileError](src/AmazonIam/Errors/RemoveRoleFromInstanceProfileError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, RemoveRoleFromInstanceProfileError&gt;&gt; RemoveRoleFromInstanceProfileAsResult(RemoveRoleFromInstanceProfileOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task TagRole(TagRoleOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds one or more tags to an IAM role. The role can be a regular role or a service-linked role. If a tag with the same key name already exists, then that tag is overwritten with the new value. A tag consists of a key name and an associated value. By assigning tags to your resources, you can do the following: Administrative grouping and discovery - Attach tags to resources to aid in organization and search. For example, you could search for all resources with the key name Project and the value MyImportantProject. Or search for all resources with the key name Cost Center and the value 41200. Access control - Include tags in IAM user-based and resource-based policies. You can use tags to restrict access to only an IAM role that has a specified tag attached. You can also restrict access to only those resources that have a certain tag attached. For examples of policies that show how to use tags to control access, see Control access using IAM tags in the IAM User Guide. Cost allocation - Use tags to help track which individuals and teams are using which Amazon Web Services resources. If any one of the tags is invalid or if you exceed the allowed maximum number of tags, then the entire req

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Roles.TagRole(new TagRoleOperationRequest
    {
        Body = new ActionTagRoleRequest
        {
            RoleName = "some example string",
            Tags = [new Tag { Key = "some example string", Value = "some example string" }],
        },
    });
}
catch (ApiException<TagRoleError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Roles.TagRoleAsResult(new TagRoleOperationRequest
{
    Body = new ActionTagRoleRequest
    {
        RoleName = "some example string",
        Tags = [new Tag { Key = "some example string", Value = "some example string" }],
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TagRoleOperationRequest](src/AmazonIam/Requests/Roles/TagRoleOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[TagRoleError](src/AmazonIam/Errors/TagRoleError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, TagRoleError&gt;&gt; TagRoleAsResult(TagRoleOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UntagRole(UntagRoleOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes the specified tags from the role. For more information about tagging, see Tagging IAM resources in the IAM User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Roles.UntagRole(new UntagRoleOperationRequest
    {
        Body = new ActionUntagRoleRequest { RoleName = "some example string", TagKeys = ["some example string"] },
    });
}
catch (ApiException<UntagRoleError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Roles.UntagRoleAsResult(new UntagRoleOperationRequest
{
    Body = new ActionUntagRoleRequest { RoleName = "some example string", TagKeys = ["some example string"] },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UntagRoleOperationRequest](src/AmazonIam/Requests/Roles/UntagRoleOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[UntagRoleError](src/AmazonIam/Errors/UntagRoleError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UntagRoleError&gt;&gt; UntagRoleAsResult(UntagRoleOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateRole(UpdateRoleOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the description or maximum session duration setting of a role.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Roles.UpdateRole(new UpdateRoleOperationRequest
    {
        Body = new ActionUpdateRoleRequest { RoleName = "some example string" },
    });
}
catch (ApiException<UpdateRoleError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Roles.UpdateRoleAsResult(new UpdateRoleOperationRequest
{
    Body = new ActionUpdateRoleRequest { RoleName = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateRoleOperationRequest](src/AmazonIam/Requests/Roles/UpdateRoleOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[UpdateRoleError](src/AmazonIam/Errors/UpdateRoleError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UpdateRoleError&gt;&gt; UpdateRoleAsResult(UpdateRoleOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## SamlProvider

> Source: [SamlProvider](src/AmazonIam/Api/SamlProvider.cs)

<details>
<summary><code>Task CreateSamlProvider(CreateSamlProviderOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an IAM resource that describes an identity provider (IdP) that supports SAML 2.0. The SAML provider resource that you create with this operation can be used as a principal in an IAM role's trust policy. Such a policy can enable federated users who sign in using the SAML IdP to assume the role. You can create an IAM role that supports Web-based single sign-on (SSO) to the Amazon Web Services Management Console or one that supports API access to Amazon Web Services. When you create the SAML provider resource, you upload a SAML metadata document that you get from your IdP. That document includes the issuer's name, expiration information, and keys that can be used to validate the SAML authentication response (assertions) that the IdP sends. You must generate the metadata document using the identity management software that is used as your organization's IdP. This operation requires Signature Version 4. For more information, see Enabling SAML 2.0 federated users to access the Amazon Web Services Management Console and About SAML 2.0-based federation in the IAM User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.SamlProvider.CreateSamlProvider(new CreateSamlProviderOperationRequest
    {
        Body = new ActionCreateSamlProviderRequest
        {
            SamlMetadataDocument = "some example string",
            Name = "some example string",
        },
    });
}
catch (ApiException<CreateSamlProviderError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.SamlProvider.CreateSamlProviderAsResult(new CreateSamlProviderOperationRequest
{
    Body = new ActionCreateSamlProviderRequest
    {
        SamlMetadataDocument = "some example string",
        Name = "some example string",
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateSamlProviderOperationRequest](src/AmazonIam/Requests/SamlProvider/CreateSamlProviderOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[CreateSamlProviderError](src/AmazonIam/Errors/CreateSamlProviderError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateSamlProviderError&gt;&gt; CreateSamlProviderAsResult(CreateSamlProviderOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteSamlProvider(DeleteSamlProviderOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a SAML provider resource in IAM. Deleting the provider resource from IAM does not update any roles that reference the SAML provider resource's ARN as a principal in their trust policies. Any attempt to assume a role that references a non-existent provider resource ARN fails. This operation requires Signature Version 4.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.SamlProvider.DeleteSamlProvider(new DeleteSamlProviderOperationRequest
    {
        Body = new ActionDeleteSamlProviderRequest { SamlProviderArn = "some example string" },
    });
}
catch (ApiException<DeleteSamlProviderError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.SamlProvider.DeleteSamlProviderAsResult(new DeleteSamlProviderOperationRequest
{
    Body = new ActionDeleteSamlProviderRequest { SamlProviderArn = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteSamlProviderOperationRequest](src/AmazonIam/Requests/SamlProvider/DeleteSamlProviderOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[DeleteSamlProviderError](src/AmazonIam/Errors/DeleteSamlProviderError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteSamlProviderError&gt;&gt; DeleteSamlProviderAsResult(DeleteSamlProviderOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetSamlProvider(GetSamlProviderOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the SAML provider metadocument that was uploaded when the IAM SAML provider resource object was created or updated. This operation requires Signature Version 4.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.SamlProvider.GetSamlProvider(new GetSamlProviderOperationRequest
    {
        Body = new ActionGetSamlProviderRequest { SamlProviderArn = "some example string" },
    });
}
catch (ApiException<GetSamlProviderError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.SamlProvider.GetSamlProviderAsResult(new GetSamlProviderOperationRequest
{
    Body = new ActionGetSamlProviderRequest { SamlProviderArn = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetSamlProviderOperationRequest](src/AmazonIam/Requests/SamlProvider/GetSamlProviderOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[GetSamlProviderError](src/AmazonIam/Errors/GetSamlProviderError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetSamlProviderError&gt;&gt; GetSamlProviderAsResult(GetSamlProviderOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListSamlProviders(ListSamlProvidersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the SAML provider resource objects defined in IAM in the account. IAM resource-listing operations return a subset of the available attributes for the resource. For example, this operation does not return tags, even though they are an attribute of the returned object. To view all of the information for a SAML provider, see GetSAMLProvider. This operation requires Signature Version 4.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.SamlProvider.ListSamlProviders(new ListSamlProvidersRequest
    {
        Body = new ActionListSamlProvidersRequest(),
    });
}
catch (ApiException<ListSamlProvidersError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.SamlProvider.ListSamlProvidersAsResult(new ListSamlProvidersRequest
{
    Body = new ActionListSamlProvidersRequest(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListSamlProvidersRequest](src/AmazonIam/Requests/SamlProvider/ListSamlProvidersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[ListSamlProvidersError](src/AmazonIam/Errors/ListSamlProvidersError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListSamlProvidersError&gt;&gt; ListSamlProvidersAsResult(ListSamlProvidersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task TagSamlProvider(TagSamlProviderOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds one or more tags to a Security Assertion Markup Language (SAML) identity provider. For more information about these providers, see About SAML 2.0-based federation . If a tag with the same key name already exists, then that tag is overwritten with the new value. A tag consists of a key name and an associated value. By assigning tags to your resources, you can do the following: Administrative grouping and discovery - Attach tags to resources to aid in organization and search. For example, you could search for all resources with the key name Project and the value MyImportantProject. Or search for all resources with the key name Cost Center and the value 41200. Access control - Include tags in IAM user-based and resource-based policies. You can use tags to restrict access to only a SAML identity provider that has a specified tag attached. For examples of policies that show how to use tags to control access, see Control access using IAM tags in the IAM User Guide. If any one of the tags is invalid or if you exceed the allowed maximum number of tags, then the entire request fails and the resource is not created. For more information about tagging, see Tagging IAM resources in the IA

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.SamlProvider.TagSamlProvider(new TagSamlProviderOperationRequest
    {
        Body = new ActionTagSamlProviderRequest
        {
            SamlProviderArn = "some example string",
            Tags = [new Tag { Key = "some example string", Value = "some example string" }],
        },
    });
}
catch (ApiException<TagSamlProviderError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.SamlProvider.TagSamlProviderAsResult(new TagSamlProviderOperationRequest
{
    Body = new ActionTagSamlProviderRequest
    {
        SamlProviderArn = "some example string",
        Tags = [new Tag { Key = "some example string", Value = "some example string" }],
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TagSamlProviderOperationRequest](src/AmazonIam/Requests/SamlProvider/TagSamlProviderOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[TagSamlProviderError](src/AmazonIam/Errors/TagSamlProviderError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, TagSamlProviderError&gt;&gt; TagSamlProviderAsResult(TagSamlProviderOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UntagSamlProvider(UntagSamlProviderOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes the specified tags from the specified Security Assertion Markup Language (SAML) identity provider in IAM. For more information about these providers, see About web identity federation. For more information about tagging, see Tagging IAM resources in the IAM User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.SamlProvider.UntagSamlProvider(new UntagSamlProviderOperationRequest
    {
        Body = new ActionUntagSamlProviderRequest
        {
            SamlProviderArn = "some example string",
            TagKeys = ["some example string"],
        },
    });
}
catch (ApiException<UntagSamlProviderError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.SamlProvider.UntagSamlProviderAsResult(new UntagSamlProviderOperationRequest
{
    Body = new ActionUntagSamlProviderRequest
    {
        SamlProviderArn = "some example string",
        TagKeys = ["some example string"],
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UntagSamlProviderOperationRequest](src/AmazonIam/Requests/SamlProvider/UntagSamlProviderOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[UntagSamlProviderError](src/AmazonIam/Errors/UntagSamlProviderError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UntagSamlProviderError&gt;&gt; UntagSamlProviderAsResult(UntagSamlProviderOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateSamlProvider(UpdateSamlProviderOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the metadata document, SAML encryption settings, and private keys for an existing SAML provider. To rotate private keys, add your new private key and then remove the old key in a separate request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.SamlProvider.UpdateSamlProvider(new UpdateSamlProviderOperationRequest
    {
        Body = new ActionUpdateSamlProviderRequest { SamlProviderArn = "some example string" },
    });
}
catch (ApiException<UpdateSamlProviderError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.SamlProvider.UpdateSamlProviderAsResult(new UpdateSamlProviderOperationRequest
{
    Body = new ActionUpdateSamlProviderRequest { SamlProviderArn = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateSamlProviderOperationRequest](src/AmazonIam/Requests/SamlProvider/UpdateSamlProviderOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[UpdateSamlProviderError](src/AmazonIam/Errors/UpdateSamlProviderError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UpdateSamlProviderError&gt;&gt; UpdateSamlProviderAsResult(UpdateSamlProviderOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ServerCertificateApi

> Source: [ServerCertificateApi](src/AmazonIam/Api/ServerCertificateApi.cs)

<details>
<summary><code>Task DeleteServerCertificate(DeleteServerCertificateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified server certificate. For more information about working with server certificates, see Working with server certificates in the IAM User Guide. This topic also includes a list of Amazon Web Services services that can use the server certificates that you manage with IAM. If you are using a server certificate with Elastic Load Balancing, deleting the certificate could have implications for your application. If Elastic Load Balancing doesn't detect the deletion of bound certificates, it may continue to use the certificates. This could cause Elastic Load Balancing to stop accepting traffic. We recommend that you remove the reference to the certificate from Elastic Load Balancing before using this command to delete the certificate. For more information, see DeleteLoadBalancerListeners in the Elastic Load Balancing API Reference.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ServerCertificateApi.DeleteServerCertificate(new DeleteServerCertificateOperationRequest
    {
        Body = new ActionDeleteServerCertificateRequest { ServerCertificateName = "some example string" },
    });
}
catch (ApiException<DeleteServerCertificateError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ServerCertificateApi.DeleteServerCertificateAsResult(
    new DeleteServerCertificateOperationRequest
    {
        Body = new ActionDeleteServerCertificateRequest { ServerCertificateName = "some example string" },
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteServerCertificateOperationRequest](src/AmazonIam/Requests/ServerCertificateApi/DeleteServerCertificateOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[DeleteServerCertificateError](src/AmazonIam/Errors/DeleteServerCertificateError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteServerCertificateError&gt;&gt; DeleteServerCertificateAsResult(DeleteServerCertificateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetServerCertificate(GetServerCertificateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about the specified server certificate stored in IAM. For more information about working with server certificates, see Working with server certificates in the IAM User Guide. This topic includes a list of Amazon Web Services services that can use the server certificates that you manage with IAM.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ServerCertificateApi.GetServerCertificate(new GetServerCertificateOperationRequest
    {
        Body = new ActionGetServerCertificateRequest { ServerCertificateName = "some example string" },
    });
}
catch (ApiException<GetServerCertificateError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ServerCertificateApi.GetServerCertificateAsResult(new GetServerCertificateOperationRequest
{
    Body = new ActionGetServerCertificateRequest { ServerCertificateName = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetServerCertificateOperationRequest](src/AmazonIam/Requests/ServerCertificateApi/GetServerCertificateOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[GetServerCertificateError](src/AmazonIam/Errors/GetServerCertificateError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetServerCertificateError&gt;&gt; GetServerCertificateAsResult(GetServerCertificateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListServerCertificates(ListServerCertificatesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the server certificates stored in IAM that have the specified path prefix. If none exist, the operation returns an empty list. You can paginate the results using the MaxItems and Marker parameters. For more information about working with server certificates, see Working with server certificates in the IAM User Guide. This topic also includes a list of Amazon Web Services services that can use the server certificates that you manage with IAM. IAM resource-listing operations return a subset of the available attributes for the resource. For example, this operation does not return tags, even though they are an attribute of the returned object. To view all of the information for a servercertificate, see GetServerCertificate.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ServerCertificateApi.ListServerCertificates(new ListServerCertificatesOperationRequest
    {
        Body = new ActionListServerCertificatesRequest(),
    });
}
catch (ApiException<ListServerCertificatesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ServerCertificateApi.ListServerCertificatesAsResult(new ListServerCertificatesOperationRequest
{
    Body = new ActionListServerCertificatesRequest(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListServerCertificatesOperationRequest](src/AmazonIam/Requests/ServerCertificateApi/ListServerCertificatesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[ListServerCertificatesError](src/AmazonIam/Errors/ListServerCertificatesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListServerCertificatesError&gt;&gt; ListServerCertificatesAsResult(ListServerCertificatesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task TagServerCertificate(TagServerCertificateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds one or more tags to an IAM server certificate. If a tag with the same key name already exists, then that tag is overwritten with the new value. For certificates in a Region supported by Certificate Manager (ACM), we recommend that you don't use IAM server certificates. Instead, use ACM to provision, manage, and deploy your server certificates. For more information about IAM server certificates, Working with server certificates in the IAM User Guide. A tag consists of a key name and an associated value. By assigning tags to your resources, you can do the following: Administrative grouping and discovery - Attach tags to resources to aid in organization and search. For example, you could search for all resources with the key name Project and the value MyImportantProject. Or search for all resources with the key name Cost Center and the value 41200. Access control - Include tags in IAM user-based and resource-based policies. You can use tags to restrict access to only a server certificate that has a specified tag attached. For examples of policies that show how to use tags to control access, see Control access using IAM tags in the IAM User Guide. Cost allocation - Use tags to hel

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ServerCertificateApi.TagServerCertificate(new TagServerCertificateOperationRequest
    {
        Body = new ActionTagServerCertificateRequest
        {
            ServerCertificateName = "some example string",
            Tags = [new Tag { Key = "some example string", Value = "some example string" }],
        },
    });
}
catch (ApiException<TagServerCertificateError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ServerCertificateApi.TagServerCertificateAsResult(new TagServerCertificateOperationRequest
{
    Body = new ActionTagServerCertificateRequest
    {
        ServerCertificateName = "some example string",
        Tags = [new Tag { Key = "some example string", Value = "some example string" }],
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TagServerCertificateOperationRequest](src/AmazonIam/Requests/ServerCertificateApi/TagServerCertificateOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[TagServerCertificateError](src/AmazonIam/Errors/TagServerCertificateError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, TagServerCertificateError&gt;&gt; TagServerCertificateAsResult(TagServerCertificateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UntagServerCertificate(UntagServerCertificateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes the specified tags from the IAM server certificate. For more information about tagging, see Tagging IAM resources in the IAM User Guide. For certificates in a Region supported by Certificate Manager (ACM), we recommend that you don't use IAM server certificates. Instead, use ACM to provision, manage, and deploy your server certificates. For more information about IAM server certificates, Working with server certificates in the IAM User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ServerCertificateApi.UntagServerCertificate(new UntagServerCertificateOperationRequest
    {
        Body = new ActionUntagServerCertificateRequest
        {
            ServerCertificateName = "some example string",
            TagKeys = ["some example string"],
        },
    });
}
catch (ApiException<UntagServerCertificateError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ServerCertificateApi.UntagServerCertificateAsResult(new UntagServerCertificateOperationRequest
{
    Body = new ActionUntagServerCertificateRequest
    {
        ServerCertificateName = "some example string",
        TagKeys = ["some example string"],
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UntagServerCertificateOperationRequest](src/AmazonIam/Requests/ServerCertificateApi/UntagServerCertificateOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[UntagServerCertificateError](src/AmazonIam/Errors/UntagServerCertificateError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UntagServerCertificateError&gt;&gt; UntagServerCertificateAsResult(UntagServerCertificateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateServerCertificate(UpdateServerCertificateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the name and/or the path of the specified server certificate stored in IAM. For more information about working with server certificates, see Working with server certificates in the IAM User Guide. This topic also includes a list of Amazon Web Services services that can use the server certificates that you manage with IAM. You should understand the implications of changing a server certificate's path or name. For more information, see Renaming a server certificate in the IAM User Guide. The person making the request (the principal), must have permission to change the server certificate with the old name and the new name. For example, to change the certificate named ProductionCert to ProdCert, the principal must have a policy that allows them to update both certificates. If the principal has permission to update the ProductionCert group, but not the ProdCert certificate, then the update fails. For more information about permissions, see Access management in the IAM User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ServerCertificateApi.UpdateServerCertificate(new UpdateServerCertificateOperationRequest
    {
        Body = new ActionUpdateServerCertificateRequest { ServerCertificateName = "some example string" },
    });
}
catch (ApiException<UpdateServerCertificateError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ServerCertificateApi.UpdateServerCertificateAsResult(
    new UpdateServerCertificateOperationRequest
    {
        Body = new ActionUpdateServerCertificateRequest { ServerCertificateName = "some example string" },
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateServerCertificateOperationRequest](src/AmazonIam/Requests/ServerCertificateApi/UpdateServerCertificateOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[UpdateServerCertificateError](src/AmazonIam/Errors/UpdateServerCertificateError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UpdateServerCertificateError&gt;&gt; UpdateServerCertificateAsResult(UpdateServerCertificateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ServiceLastAccessedDetail

> Source: [ServiceLastAccessedDetail](src/AmazonIam/Api/ServiceLastAccessedDetail.cs)

<details>
<summary><code>Task GenerateServiceLastAccessedDetails(GenerateServiceLastAccessedDetailsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Generates a report that includes details about when an IAM resource (user, group, role, or policy) was last used in an attempt to access Amazon Web Services services. Recent activity usually appears within four hours. IAM reports activity for at least the last 400 days, or less if your Region began supporting this feature within the last year. For more information, see Regions where data is tracked. For more information about services and actions for which action last accessed information is displayed, see IAM action last accessed information services and actions. The service last accessed data includes all attempts to access an Amazon Web Services API, not just the successful ones. This includes all attempts that were made using the Amazon Web Services Management Console, the Amazon Web Services API through any of the SDKs, or any of the command line tools. An unexpected entry in the service last accessed data does not mean that your account has been compromised, because the request might have been denied. Refer to your CloudTrail logs as the authoritative source for information about all API calls and whether they were successful or denied access. For more information, see Loggin

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ServiceLastAccessedDetail.GenerateServiceLastAccessedDetails(
        new GenerateServiceLastAccessedDetailsOperationRequest
        {
            Body = new ActionGenerateServiceLastAccessedDetailsRequest { Arn = "some example string" },
        });
}
catch (ApiException<GenerateServiceLastAccessedDetailsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ServiceLastAccessedDetail.GenerateServiceLastAccessedDetailsAsResult(
    new GenerateServiceLastAccessedDetailsOperationRequest
    {
        Body = new ActionGenerateServiceLastAccessedDetailsRequest { Arn = "some example string" },
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GenerateServiceLastAccessedDetailsOperationRequest](src/AmazonIam/Requests/ServiceLastAccessedDetail/GenerateServiceLastAccessedDetailsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[GenerateServiceLastAccessedDetailsError](src/AmazonIam/Errors/GenerateServiceLastAccessedDetailsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GenerateServiceLastAccessedDetailsError&gt;&gt; GenerateServiceLastAccessedDetailsAsResult(GenerateServiceLastAccessedDetailsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetServiceLastAccessedDetails(GetServiceLastAccessedDetailsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a service last accessed report that was created using the GenerateServiceLastAccessedDetails operation. You can use the JobId parameter in GetServiceLastAccessedDetails to retrieve the status of your report job. When the report is complete, you can retrieve the generated report. The report includes a list of Amazon Web Services services that the resource (user, group, role, or managed policy) can access. Service last accessed data does not use other policy types when determining whether a resource could access a service. These other policy types include resource-based policies, access control lists, Organizations policies, IAM permissions boundaries, and STS assume role policies. It only applies permissions policy logic. For more about the evaluation of policy types, see Evaluating policies in the IAM User Guide. For each service that the resource could access using permissions policies, the operation returns details about the most recent access attempt. If there was no attempt, the service is listed without details about the most recent attempt to access the service. If the operation fails, the GetServiceLastAccessedDetails operation returns the reason that it failed. Th

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ServiceLastAccessedDetail.GetServiceLastAccessedDetails(
        new GetServiceLastAccessedDetailsOperationRequest
        {
            Body = new ActionGetServiceLastAccessedDetailsRequest { JobId = "some example string" },
        });
}
catch (ApiException<GetServiceLastAccessedDetailsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ServiceLastAccessedDetail.GetServiceLastAccessedDetailsAsResult(
    new GetServiceLastAccessedDetailsOperationRequest
    {
        Body = new ActionGetServiceLastAccessedDetailsRequest { JobId = "some example string" },
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetServiceLastAccessedDetailsOperationRequest](src/AmazonIam/Requests/ServiceLastAccessedDetail/GetServiceLastAccessedDetailsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[GetServiceLastAccessedDetailsError](src/AmazonIam/Errors/GetServiceLastAccessedDetailsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetServiceLastAccessedDetailsError&gt;&gt; GetServiceLastAccessedDetailsAsResult(GetServiceLastAccessedDetailsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetServiceLastAccessedDetailsWithEntities(GetServiceLastAccessedDetailsWithEntitiesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

After you generate a group or policy report using the GenerateServiceLastAccessedDetails operation, you can use the JobId parameter in GetServiceLastAccessedDetailsWithEntities. This operation retrieves the status of your report job and a list of entities that could have used group or policy permissions to access the specified service. Group – For a group report, this operation returns a list of users in the group that could have used the group’s policies in an attempt to access the service. Policy – For a policy report, this operation returns a list of entities (users or roles) that could have used the policy in an attempt to access the service. You can also use this operation for user or role reports to retrieve details about those entities. If the operation fails, the GetServiceLastAccessedDetailsWithEntities operation returns the reason that it failed. By default, the list of associated entities is sorted by date, with the most recent access listed first.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ServiceLastAccessedDetail.GetServiceLastAccessedDetailsWithEntities(
        new GetServiceLastAccessedDetailsWithEntitiesOperationRequest
        {
            Body = new ActionGetServiceLastAccessedDetailsWithEntitiesRequest
            {
                JobId = "some example string",
                ServiceNamespace = "some example string",
            },
        });
}
catch (ApiException<GetServiceLastAccessedDetailsWithEntitiesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ServiceLastAccessedDetail.GetServiceLastAccessedDetailsWithEntitiesAsResult(
    new GetServiceLastAccessedDetailsWithEntitiesOperationRequest
    {
        Body = new ActionGetServiceLastAccessedDetailsWithEntitiesRequest
        {
            JobId = "some example string",
            ServiceNamespace = "some example string",
        },
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetServiceLastAccessedDetailsWithEntitiesOperationRequest](src/AmazonIam/Requests/ServiceLastAccessedDetail/GetServiceLastAccessedDetailsWithEntitiesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[GetServiceLastAccessedDetailsWithEntitiesError](src/AmazonIam/Errors/GetServiceLastAccessedDetailsWithEntitiesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetServiceLastAccessedDetailsWithEntitiesError&gt;&gt; GetServiceLastAccessedDetailsWithEntitiesAsResult(GetServiceLastAccessedDetailsWithEntitiesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ServiceSpecificCredentialApi

> Source: [ServiceSpecificCredentialApi](src/AmazonIam/Api/ServiceSpecificCredentialApi.cs)

<details>
<summary><code>Task CreateServiceSpecificCredential(CreateServiceSpecificCredentialOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Generates a set of credentials consisting of a user name and password that can be used to access the service specified in the request. These credentials are generated by IAM, and can be used only for the specified service. You can have a maximum of two sets of service-specific credentials for each supported service per user. You can reset the password to a new service-generated value by calling ResetServiceSpecificCredential. For more information about using service-specific credentials to authenticate to an Amazon Web Services service, refer to the following docs: For service-specific credentials with CodeCommit, refer to IAM credentials for CodeCommit: Git credentials, SSH keys, and Amazon Web Services access keys in the IAM User Guide. For service-specific credentials with Amazon Keyspaces (for Apache Cassandra), refer to Use IAM with Amazon Keyspaces (for Apache Cassandra) in the IAM User Guide. For services that support long-term API keys, refer to API keys for Amazon Web Services services in the IAM User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ServiceSpecificCredentialApi.CreateServiceSpecificCredential(
        new CreateServiceSpecificCredentialOperationRequest
        {
            Body = new ActionCreateServiceSpecificCredentialRequest
            {
                UserName = "some example string",
                ServiceName = "some example string",
            },
        });
}
catch (ApiException<CreateServiceSpecificCredentialError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ServiceSpecificCredentialApi.CreateServiceSpecificCredentialAsResult(
    new CreateServiceSpecificCredentialOperationRequest
    {
        Body = new ActionCreateServiceSpecificCredentialRequest
        {
            UserName = "some example string",
            ServiceName = "some example string",
        },
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateServiceSpecificCredentialOperationRequest](src/AmazonIam/Requests/ServiceSpecificCredentialApi/CreateServiceSpecificCredentialOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[CreateServiceSpecificCredentialError](src/AmazonIam/Errors/CreateServiceSpecificCredentialError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateServiceSpecificCredentialError&gt;&gt; CreateServiceSpecificCredentialAsResult(CreateServiceSpecificCredentialOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteServiceSpecificCredential(DeleteServiceSpecificCredentialOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified service-specific credential.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ServiceSpecificCredentialApi.DeleteServiceSpecificCredential(
        new DeleteServiceSpecificCredentialOperationRequest
        {
            Body = new ActionDeleteServiceSpecificCredentialRequest
            {
                ServiceSpecificCredentialId = "some example string",
            },
        });
}
catch (ApiException<DeleteServiceSpecificCredentialError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ServiceSpecificCredentialApi.DeleteServiceSpecificCredentialAsResult(
    new DeleteServiceSpecificCredentialOperationRequest
    {
        Body = new ActionDeleteServiceSpecificCredentialRequest { ServiceSpecificCredentialId = "some example string" },
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteServiceSpecificCredentialOperationRequest](src/AmazonIam/Requests/ServiceSpecificCredentialApi/DeleteServiceSpecificCredentialOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[DeleteServiceSpecificCredentialError](src/AmazonIam/Errors/DeleteServiceSpecificCredentialError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteServiceSpecificCredentialError&gt;&gt; DeleteServiceSpecificCredentialAsResult(DeleteServiceSpecificCredentialOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListServiceSpecificCredentials(ListServiceSpecificCredentialsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about the service-specific credentials associated with the specified IAM user. If none exists, the operation returns an empty list. The service-specific credentials returned by this operation are used only for authenticating the IAM user to a specific service. For more information about using service-specific credentials to authenticate to an Amazon Web Services service, refer to the following docs: For service-specific credentials with CodeCommit, refer to IAM credentials for CodeCommit: Git credentials, SSH keys, and Amazon Web Services access keys in the IAM User Guide. For service-specific credentials with Amazon Keyspaces (for Apache Cassandra), refer to Use IAM with Amazon Keyspaces (for Apache Cassandra) in the IAM User Guide. For services that support long-term API keys, refer to API keys for Amazon Web Services services in the IAM User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ServiceSpecificCredentialApi.ListServiceSpecificCredentials(
        new ListServiceSpecificCredentialsOperationRequest
        {
            Body = new ActionListServiceSpecificCredentialsRequest(),
        });
}
catch (ApiException<ListServiceSpecificCredentialsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ServiceSpecificCredentialApi.ListServiceSpecificCredentialsAsResult(
    new ListServiceSpecificCredentialsOperationRequest { Body = new ActionListServiceSpecificCredentialsRequest() });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListServiceSpecificCredentialsOperationRequest](src/AmazonIam/Requests/ServiceSpecificCredentialApi/ListServiceSpecificCredentialsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[ListServiceSpecificCredentialsError](src/AmazonIam/Errors/ListServiceSpecificCredentialsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListServiceSpecificCredentialsError&gt;&gt; ListServiceSpecificCredentialsAsResult(ListServiceSpecificCredentialsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ResetServiceSpecificCredential(ResetServiceSpecificCredentialOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Resets the password for a service-specific credential. The new password is Amazon Web Services generated and cryptographically strong. It cannot be configured by the user. Resetting the password immediately invalidates the previous password associated with this user.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ServiceSpecificCredentialApi.ResetServiceSpecificCredential(
        new ResetServiceSpecificCredentialOperationRequest
        {
            Body = new ActionResetServiceSpecificCredentialRequest
            {
                ServiceSpecificCredentialId = "some example string",
            },
        });
}
catch (ApiException<ResetServiceSpecificCredentialError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ServiceSpecificCredentialApi.ResetServiceSpecificCredentialAsResult(
    new ResetServiceSpecificCredentialOperationRequest
    {
        Body = new ActionResetServiceSpecificCredentialRequest { ServiceSpecificCredentialId = "some example string" },
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ResetServiceSpecificCredentialOperationRequest](src/AmazonIam/Requests/ServiceSpecificCredentialApi/ResetServiceSpecificCredentialOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[ResetServiceSpecificCredentialError](src/AmazonIam/Errors/ResetServiceSpecificCredentialError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ResetServiceSpecificCredentialError&gt;&gt; ResetServiceSpecificCredentialAsResult(ResetServiceSpecificCredentialOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateServiceSpecificCredential(UpdateServiceSpecificCredentialOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Sets the status of a service-specific credential to Active or Inactive. Service-specific credentials that are inactive cannot be used for authentication to the service. This operation can be used to disable a user's service-specific credential as part of a credential rotation work flow.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ServiceSpecificCredentialApi.UpdateServiceSpecificCredential(
        new UpdateServiceSpecificCredentialOperationRequest
        {
            Body = new ActionUpdateServiceSpecificCredentialRequest
            {
                ServiceSpecificCredentialId = "some example string",
                Status = StatusVariantFsloml.Active,
            },
        });
}
catch (ApiException<UpdateServiceSpecificCredentialError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ServiceSpecificCredentialApi.UpdateServiceSpecificCredentialAsResult(
    new UpdateServiceSpecificCredentialOperationRequest
    {
        Body = new ActionUpdateServiceSpecificCredentialRequest
        {
            ServiceSpecificCredentialId = "some example string",
            Status = StatusVariantFsloml.Active,
        },
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateServiceSpecificCredentialOperationRequest](src/AmazonIam/Requests/ServiceSpecificCredentialApi/UpdateServiceSpecificCredentialOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[UpdateServiceSpecificCredentialError](src/AmazonIam/Errors/UpdateServiceSpecificCredentialError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UpdateServiceSpecificCredentialError&gt;&gt; UpdateServiceSpecificCredentialAsResult(UpdateServiceSpecificCredentialOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## SigningCertificateApi

> Source: [SigningCertificateApi](src/AmazonIam/Api/SigningCertificateApi.cs)

<details>
<summary><code>Task DeleteSigningCertificate(DeleteSigningCertificateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a signing certificate associated with the specified IAM user. If you do not specify a user name, IAM determines the user name implicitly based on the Amazon Web Services access key ID signing the request. This operation works for access keys under the Amazon Web Services account. Consequently, you can use this operation to manage Amazon Web Services account root user credentials even if the Amazon Web Services account has no associated IAM users.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.SigningCertificateApi.DeleteSigningCertificate(new DeleteSigningCertificateOperationRequest
    {
        Body = new ActionDeleteSigningCertificateRequest { CertificateId = "some example string" },
    });
}
catch (ApiException<DeleteSigningCertificateError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.SigningCertificateApi.DeleteSigningCertificateAsResult(
    new DeleteSigningCertificateOperationRequest
    {
        Body = new ActionDeleteSigningCertificateRequest { CertificateId = "some example string" },
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteSigningCertificateOperationRequest](src/AmazonIam/Requests/SigningCertificateApi/DeleteSigningCertificateOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[DeleteSigningCertificateError](src/AmazonIam/Errors/DeleteSigningCertificateError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteSigningCertificateError&gt;&gt; DeleteSigningCertificateAsResult(DeleteSigningCertificateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListSigningCertificates(ListSigningCertificatesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about the signing certificates associated with the specified IAM user. If none exists, the operation returns an empty list. Although each user is limited to a small number of signing certificates, you can still paginate the results using the MaxItems and Marker parameters. If the UserName field is not specified, the user name is determined implicitly based on the Amazon Web Services access key ID used to sign the request for this operation. This operation works for access keys under the Amazon Web Services account. Consequently, you can use this operation to manage Amazon Web Services account root user credentials even if the Amazon Web Services account has no associated users.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.SigningCertificateApi.ListSigningCertificates(new ListSigningCertificatesOperationRequest
    {
        Body = new ActionListSigningCertificatesRequest(),
    });
}
catch (ApiException<ListSigningCertificatesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.SigningCertificateApi.ListSigningCertificatesAsResult(
    new ListSigningCertificatesOperationRequest { Body = new ActionListSigningCertificatesRequest() });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListSigningCertificatesOperationRequest](src/AmazonIam/Requests/SigningCertificateApi/ListSigningCertificatesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[ListSigningCertificatesError](src/AmazonIam/Errors/ListSigningCertificatesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListSigningCertificatesError&gt;&gt; ListSigningCertificatesAsResult(ListSigningCertificatesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateSigningCertificate(UpdateSigningCertificateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Changes the status of the specified user signing certificate from active to disabled, or vice versa. This operation can be used to disable an IAM user's signing certificate as part of a certificate rotation work flow. If the UserName field is not specified, the user name is determined implicitly based on the Amazon Web Services access key ID used to sign the request. This operation works for access keys under the Amazon Web Services account. Consequently, you can use this operation to manage Amazon Web Services account root user credentials even if the Amazon Web Services account has no associated users.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.SigningCertificateApi.UpdateSigningCertificate(new UpdateSigningCertificateOperationRequest
    {
        Body = new ActionUpdateSigningCertificateRequest
        {
            CertificateId = "some example string",
            Status = StatusVariantTpbctm.Active,
        },
    });
}
catch (ApiException<UpdateSigningCertificateError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.SigningCertificateApi.UpdateSigningCertificateAsResult(
    new UpdateSigningCertificateOperationRequest
    {
        Body = new ActionUpdateSigningCertificateRequest
        {
            CertificateId = "some example string",
            Status = StatusVariantTpbctm.Active,
        },
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateSigningCertificateOperationRequest](src/AmazonIam/Requests/SigningCertificateApi/UpdateSigningCertificateOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[UpdateSigningCertificateError](src/AmazonIam/Errors/UpdateSigningCertificateError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UpdateSigningCertificateError&gt;&gt; UpdateSigningCertificateAsResult(UpdateSigningCertificateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## SshPublicKeyApi

> Source: [SshPublicKeyApi](src/AmazonIam/Api/SshPublicKeyApi.cs)

<details>
<summary><code>Task DeleteSshPublicKey(DeleteSshPublicKeyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified SSH public key. The SSH public key deleted by this operation is used only for authenticating the associated IAM user to an CodeCommit repository. For more information about using SSH keys to authenticate to an CodeCommit repository, see Set up CodeCommit for SSH connections in the CodeCommit User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.SshPublicKeyApi.DeleteSshPublicKey(new DeleteSshPublicKeyOperationRequest
    {
        Body = new ActionDeleteSshPublicKeyRequest
        {
            UserName = "some example string",
            SshPublicKeyId = "some example string",
        },
    });
}
catch (ApiException<DeleteSshPublicKeyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.SshPublicKeyApi.DeleteSshPublicKeyAsResult(new DeleteSshPublicKeyOperationRequest
{
    Body = new ActionDeleteSshPublicKeyRequest
    {
        UserName = "some example string",
        SshPublicKeyId = "some example string",
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteSshPublicKeyOperationRequest](src/AmazonIam/Requests/SshPublicKeyApi/DeleteSshPublicKeyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[DeleteSshPublicKeyError](src/AmazonIam/Errors/DeleteSshPublicKeyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteSshPublicKeyError&gt;&gt; DeleteSshPublicKeyAsResult(DeleteSshPublicKeyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetSshPublicKey(GetSshPublicKeyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the specified SSH public key, including metadata about the key. The SSH public key retrieved by this operation is used only for authenticating the associated IAM user to an CodeCommit repository. For more information about using SSH keys to authenticate to an CodeCommit repository, see Set up CodeCommit for SSH connections in the CodeCommit User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.SshPublicKeyApi.GetSshPublicKey(new GetSshPublicKeyOperationRequest
    {
        Body = new ActionGetSshPublicKeyRequest
        {
            UserName = "some example string",
            SshPublicKeyId = "some example string",
            Encoding = Encoding.Ssh,
        },
    });
}
catch (ApiException<GetSshPublicKeyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.SshPublicKeyApi.GetSshPublicKeyAsResult(new GetSshPublicKeyOperationRequest
{
    Body = new ActionGetSshPublicKeyRequest
    {
        UserName = "some example string",
        SshPublicKeyId = "some example string",
        Encoding = Encoding.Ssh,
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetSshPublicKeyOperationRequest](src/AmazonIam/Requests/SshPublicKeyApi/GetSshPublicKeyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[GetSshPublicKeyError](src/AmazonIam/Errors/GetSshPublicKeyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetSshPublicKeyError&gt;&gt; GetSshPublicKeyAsResult(GetSshPublicKeyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListSshPublicKeys(ListSshPublicKeysOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about the SSH public keys associated with the specified IAM user. If none exists, the operation returns an empty list. The SSH public keys returned by this operation are used only for authenticating the IAM user to an CodeCommit repository. For more information about using SSH keys to authenticate to an CodeCommit repository, see Set up CodeCommit for SSH connections in the CodeCommit User Guide. Although each user is limited to a small number of keys, you can still paginate the results using the MaxItems and Marker parameters.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.SshPublicKeyApi.ListSshPublicKeys(new ListSshPublicKeysOperationRequest
    {
        Body = new ActionListSshPublicKeysRequest(),
    });
}
catch (ApiException<ListSshPublicKeysError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.SshPublicKeyApi.ListSshPublicKeysAsResult(new ListSshPublicKeysOperationRequest
{
    Body = new ActionListSshPublicKeysRequest(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListSshPublicKeysOperationRequest](src/AmazonIam/Requests/SshPublicKeyApi/ListSshPublicKeysOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[ListSshPublicKeysError](src/AmazonIam/Errors/ListSshPublicKeysError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListSshPublicKeysError&gt;&gt; ListSshPublicKeysAsResult(ListSshPublicKeysOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateSshPublicKey(UpdateSshPublicKeyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Sets the status of an IAM user's SSH public key to active or inactive. SSH public keys that are inactive cannot be used for authentication. This operation can be used to disable a user's SSH public key as part of a key rotation work flow. The SSH public key affected by this operation is used only for authenticating the associated IAM user to an CodeCommit repository. For more information about using SSH keys to authenticate to an CodeCommit repository, see Set up CodeCommit for SSH connections in the CodeCommit User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.SshPublicKeyApi.UpdateSshPublicKey(new UpdateSshPublicKeyOperationRequest
    {
        Body = new ActionUpdateSshPublicKeyRequest
        {
            UserName = "some example string",
            SshPublicKeyId = "some example string",
            Status = StatusVariantJnmtou.Active,
        },
    });
}
catch (ApiException<UpdateSshPublicKeyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.SshPublicKeyApi.UpdateSshPublicKeyAsResult(new UpdateSshPublicKeyOperationRequest
{
    Body = new ActionUpdateSshPublicKeyRequest
    {
        UserName = "some example string",
        SshPublicKeyId = "some example string",
        Status = StatusVariantJnmtou.Active,
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateSshPublicKeyOperationRequest](src/AmazonIam/Requests/SshPublicKeyApi/UpdateSshPublicKeyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[UpdateSshPublicKeyError](src/AmazonIam/Errors/UpdateSshPublicKeyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UpdateSshPublicKeyError&gt;&gt; UpdateSshPublicKeyAsResult(UpdateSshPublicKeyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Trustanchor

> Source: [Trustanchor](src/AmazonIam/Api/Trustanchor.cs)

<details>
<summary><code>Task&lt;TrustAnchorDetailResponse&gt; CreateTrustAnchor2(CreateTrustAnchor2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a trust anchor to establish trust between IAM Roles Anywhere and your certificate authority (CA). You can define a trust anchor as a reference to an Private Certificate Authority (Private CA) or by uploading a CA certificate. Your Amazon Web Services workloads can authenticate with the trust anchor using certificates issued by the CA in exchange for temporary Amazon Web Services credentials. Required permissions: rolesanywhere:CreateTrustAnchor.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Trustanchor.CreateTrustAnchor2(new CreateTrustAnchor2Request());
    // TODO: Handle 'response' of type TrustAnchorDetailResponse
}
catch (ApiException<CreateTrustAnchor2Error> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Trustanchor.CreateTrustAnchor2AsResult(new CreateTrustAnchor2Request());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type TrustAnchorDetailResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateTrustAnchor2Request](src/AmazonIam/Requests/Trustanchor/CreateTrustAnchor2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[TrustAnchorDetailResponse](src/AmazonIam/Models/TrustAnchorDetailResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[CreateTrustAnchor2Error](src/AmazonIam/Errors/CreateTrustAnchor2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;TrustAnchorDetailResponse, CreateTrustAnchor2Error&gt;&gt; CreateTrustAnchor2AsResult(CreateTrustAnchor2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;TrustAnchorDetailResponse&gt; DeleteTrustAnchor(DeleteTrustAnchorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a trust anchor. Required permissions: rolesanywhere:DeleteTrustAnchor.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Trustanchor.DeleteTrustAnchor(new DeleteTrustAnchorRequest
    {
        TrustAnchorId = "some example string",
    });
    // TODO: Handle 'response' of type TrustAnchorDetailResponse
}
catch (ApiException<DeleteTrustAnchorError> ex)
{
    if (ex.Error.TryGetAccessDeniedException(out var error))
    {
        // TODO: Handle 'error' of type AccessDeniedException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Trustanchor.DeleteTrustAnchorAsResult(new DeleteTrustAnchorRequest
{
    TrustAnchorId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type TrustAnchorDetailResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetAccessDeniedException(out var payload))
    {
        // TODO: Handle 'payload' of type AccessDeniedException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteTrustAnchorRequest](src/AmazonIam/Requests/Trustanchor/DeleteTrustAnchorRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[TrustAnchorDetailResponse](src/AmazonIam/Models/TrustAnchorDetailResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[DeleteTrustAnchorError](src/AmazonIam/Errors/DeleteTrustAnchorError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;TrustAnchorDetailResponse, DeleteTrustAnchorError&gt;&gt; DeleteTrustAnchorAsResult(DeleteTrustAnchorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;TrustAnchorDetailResponse&gt; GetTrustAnchor(GetTrustAnchorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets a trust anchor. Required permissions: rolesanywhere:GetTrustAnchor.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Trustanchor.GetTrustAnchor(new GetTrustAnchorRequest
    {
        TrustAnchorId = "some example string",
    });
    // TODO: Handle 'response' of type TrustAnchorDetailResponse
}
catch (ApiException<GetTrustAnchorError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Trustanchor.GetTrustAnchorAsResult(new GetTrustAnchorRequest
{
    TrustAnchorId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type TrustAnchorDetailResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetTrustAnchorRequest](src/AmazonIam/Requests/Trustanchor/GetTrustAnchorRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[TrustAnchorDetailResponse](src/AmazonIam/Models/TrustAnchorDetailResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[GetTrustAnchorError](src/AmazonIam/Errors/GetTrustAnchorError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;TrustAnchorDetailResponse, GetTrustAnchorError&gt;&gt; GetTrustAnchorAsResult(GetTrustAnchorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListTrustAnchorsResponse&gt; ListTrustAnchors2(ListTrustAnchors2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the trust anchors in the authenticated account and Amazon Web Services Region. Required permissions: rolesanywhere:ListTrustAnchors.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Trustanchor.ListTrustAnchors2(new ListTrustAnchors2Request());
    // TODO: Handle 'response' of type ListTrustAnchorsResponse
}
catch (ApiException<ListTrustAnchors2Error> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Trustanchor.ListTrustAnchors2AsResult(new ListTrustAnchors2Request());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListTrustAnchorsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTrustAnchors2Request](src/AmazonIam/Requests/Trustanchor/ListTrustAnchors2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListTrustAnchorsResponse](src/AmazonIam/Models/ListTrustAnchorsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[ListTrustAnchors2Error](src/AmazonIam/Errors/ListTrustAnchors2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListTrustAnchorsResponse, ListTrustAnchors2Error&gt;&gt; ListTrustAnchors2AsResult(ListTrustAnchors2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;TrustAnchorDetailResponse&gt; UpdateTrustAnchor(UpdateTrustAnchorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a trust anchor. You establish trust between IAM Roles Anywhere and your certificate authority (CA) by configuring a trust anchor. You can define a trust anchor as a reference to an Private Certificate Authority (Private CA) or by uploading a CA certificate. Your Amazon Web Services workloads can authenticate with the trust anchor using certificates issued by the CA in exchange for temporary Amazon Web Services credentials. Required permissions: rolesanywhere:UpdateTrustAnchor.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Trustanchor.UpdateTrustAnchor(new UpdateTrustAnchorRequest
    {
        TrustAnchorId = "some example string",
    });
    // TODO: Handle 'response' of type TrustAnchorDetailResponse
}
catch (ApiException<UpdateTrustAnchorError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Trustanchor.UpdateTrustAnchorAsResult(new UpdateTrustAnchorRequest
{
    TrustAnchorId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type TrustAnchorDetailResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateTrustAnchorRequest](src/AmazonIam/Requests/Trustanchor/UpdateTrustAnchorRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[TrustAnchorDetailResponse](src/AmazonIam/Models/TrustAnchorDetailResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[UpdateTrustAnchorError](src/AmazonIam/Errors/UpdateTrustAnchorError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;TrustAnchorDetailResponse, UpdateTrustAnchorError&gt;&gt; UpdateTrustAnchorAsResult(UpdateTrustAnchorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## UserPolicy

> Source: [UserPolicy](src/AmazonIam/Api/UserPolicy.cs)

<details>
<summary><code>Task AttachUserPolicy2(AttachUserPolicy2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Attaches the specified managed policy to the specified user. You use this operation to attach a managed policy to a user. To embed an inline policy in a user, use PutUserPolicy . As a best practice, you can validate your IAM policies. To learn more, see Validating IAM policies in the IAM User Guide. For more information about policies, see Managed policies and inline policies in the IAM User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.UserPolicy.AttachUserPolicy2(new AttachUserPolicy2Request
    {
        Body = new ActionAttachUserPolicyRequest
        {
            UserName = "some example string",
            PolicyArn = "some example string",
        },
    });
}
catch (ApiException<AttachUserPolicy2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.UserPolicy.AttachUserPolicy2AsResult(new AttachUserPolicy2Request
{
    Body = new ActionAttachUserPolicyRequest { UserName = "some example string", PolicyArn = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AttachUserPolicy2Request](src/AmazonIam/Requests/UserPolicy/AttachUserPolicy2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[AttachUserPolicy2Error](src/AmazonIam/Errors/AttachUserPolicy2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, AttachUserPolicy2Error&gt;&gt; AttachUserPolicy2AsResult(AttachUserPolicy2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteUserPolicy(DeleteUserPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified inline policy that is embedded in the specified IAM user. A user can also have managed policies attached to it. To detach a managed policy from a user, use DetachUserPolicy. For more information about policies, refer to Managed policies and inline policies in the IAM User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.UserPolicy.DeleteUserPolicy(new DeleteUserPolicyOperationRequest
    {
        Body = new ActionDeleteUserPolicyRequest
        {
            UserName = "some example string",
            PolicyName = "some example string",
        },
    });
}
catch (ApiException<DeleteUserPolicyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.UserPolicy.DeleteUserPolicyAsResult(new DeleteUserPolicyOperationRequest
{
    Body = new ActionDeleteUserPolicyRequest { UserName = "some example string", PolicyName = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteUserPolicyOperationRequest](src/AmazonIam/Requests/UserPolicy/DeleteUserPolicyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[DeleteUserPolicyError](src/AmazonIam/Errors/DeleteUserPolicyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteUserPolicyError&gt;&gt; DeleteUserPolicyAsResult(DeleteUserPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DetachUserPolicy2(DetachUserPolicy2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes the specified managed policy from the specified user. A user can also have inline policies embedded with it. To delete an inline policy, use DeleteUserPolicy. For information about policies, see Managed policies and inline policies in the IAM User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.UserPolicy.DetachUserPolicy2(new DetachUserPolicy2Request
    {
        Body = new ActionDetachUserPolicyRequest
        {
            UserName = "some example string",
            PolicyArn = "some example string",
        },
    });
}
catch (ApiException<DetachUserPolicy2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.UserPolicy.DetachUserPolicy2AsResult(new DetachUserPolicy2Request
{
    Body = new ActionDetachUserPolicyRequest { UserName = "some example string", PolicyArn = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DetachUserPolicy2Request](src/AmazonIam/Requests/UserPolicy/DetachUserPolicy2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[DetachUserPolicy2Error](src/AmazonIam/Errors/DetachUserPolicy2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DetachUserPolicy2Error&gt;&gt; DetachUserPolicy2AsResult(DetachUserPolicy2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetUserPolicy(GetUserPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the specified inline policy document that is embedded in the specified IAM user. Policies returned by this operation are URL-encoded compliant with RFC 3986. You can use a URL decoding method to convert the policy back to plain JSON text. For example, if you use Java, you can use the decode method of the java.net.URLDecoder utility class in the Java SDK. Other languages and SDKs provide similar functionality, and some SDKs do this decoding automatically. An IAM user can also have managed policies attached to it. To retrieve a managed policy document that is attached to a user, use GetPolicy to determine the policy's default version. Then use GetPolicyVersion to retrieve the policy document. For more information about policies, see Managed policies and inline policies in the IAM User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.UserPolicy.GetUserPolicy(new GetUserPolicyOperationRequest
    {
        Body = new ActionGetUserPolicyRequest { UserName = "some example string", PolicyName = "some example string" },
    });
}
catch (ApiException<GetUserPolicyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.UserPolicy.GetUserPolicyAsResult(new GetUserPolicyOperationRequest
{
    Body = new ActionGetUserPolicyRequest { UserName = "some example string", PolicyName = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetUserPolicyOperationRequest](src/AmazonIam/Requests/UserPolicy/GetUserPolicyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[GetUserPolicyError](src/AmazonIam/Errors/GetUserPolicyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetUserPolicyError&gt;&gt; GetUserPolicyAsResult(GetUserPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListUserPolicies(ListUserPoliciesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the names of the inline policies embedded in the specified IAM user. An IAM user can also have managed policies attached to it. To list the managed policies that are attached to a user, use ListAttachedUserPolicies. For more information about policies, see Managed policies and inline policies in the IAM User Guide. You can paginate the results using the MaxItems and Marker parameters. If there are no inline policies embedded with the specified user, the operation returns an empty list.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.UserPolicy.ListUserPolicies(new ListUserPoliciesOperationRequest
    {
        Body = new ActionListUserPoliciesRequest { UserName = "some example string" },
    });
}
catch (ApiException<ListUserPoliciesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.UserPolicy.ListUserPoliciesAsResult(new ListUserPoliciesOperationRequest
{
    Body = new ActionListUserPoliciesRequest { UserName = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListUserPoliciesOperationRequest](src/AmazonIam/Requests/UserPolicy/ListUserPoliciesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[ListUserPoliciesError](src/AmazonIam/Errors/ListUserPoliciesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListUserPoliciesError&gt;&gt; ListUserPoliciesAsResult(ListUserPoliciesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutUserPolicy(PutUserPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds or updates an inline policy document that is embedded in the specified IAM user. An IAM user can also have a managed policy attached to it. To attach a managed policy to a user, use AttachUserPolicy . To create a new managed policy, use CreatePolicy . For information about policies, see Managed policies and inline policies in the IAM User Guide. For information about the maximum number of inline policies that you can embed in a user, see IAM and STS quotas in the IAM User Guide. Because policy documents can be large, you should use POST rather than GET when calling PutUserPolicy. For general information about using the Query API with IAM, see Making query requests in the IAM User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.UserPolicy.PutUserPolicy(new PutUserPolicyOperationRequest
    {
        Body = new ActionPutUserPolicyRequest
        {
            UserName = "some example string",
            PolicyName = "some example string",
            PolicyDocument = "some example string",
        },
    });
}
catch (ApiException<PutUserPolicyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.UserPolicy.PutUserPolicyAsResult(new PutUserPolicyOperationRequest
{
    Body = new ActionPutUserPolicyRequest
    {
        UserName = "some example string",
        PolicyName = "some example string",
        PolicyDocument = "some example string",
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutUserPolicyOperationRequest](src/AmazonIam/Requests/UserPolicy/PutUserPolicyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[PutUserPolicyError](src/AmazonIam/Errors/PutUserPolicyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, PutUserPolicyError&gt;&gt; PutUserPolicyAsResult(PutUserPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Users

> Source: [Users](src/AmazonIam/Api/Users.cs)

<details>
<summary><code>Task AddUserToGroup2(AddUserToGroup2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds the specified user to the specified group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Users.AddUserToGroup2(new AddUserToGroup2Request
    {
        Body = new ActionAddUserToGroupRequest { GroupName = "some example string", UserName = "some example string" },
    });
}
catch (ApiException<AddUserToGroup2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Users.AddUserToGroup2AsResult(new AddUserToGroup2Request
{
    Body = new ActionAddUserToGroupRequest { GroupName = "some example string", UserName = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AddUserToGroup2Request](src/AmazonIam/Requests/Users/AddUserToGroup2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[AddUserToGroup2Error](src/AmazonIam/Errors/AddUserToGroup2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, AddUserToGroup2Error&gt;&gt; AddUserToGroup2AsResult(AddUserToGroup2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateUser(CreateUserOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new IAM user for your Amazon Web Services account. For information about quotas for the number of IAM users you can create, see IAM and STS quotas in the IAM User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Users.CreateUser(new CreateUserOperationRequest
    {
        Body = new ActionCreateUserRequest { UserName = "some example string" },
    });
}
catch (ApiException<CreateUserError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Users.CreateUserAsResult(new CreateUserOperationRequest
{
    Body = new ActionCreateUserRequest { UserName = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateUserOperationRequest](src/AmazonIam/Requests/Users/CreateUserOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[CreateUserError](src/AmazonIam/Errors/CreateUserError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateUserError&gt;&gt; CreateUserAsResult(CreateUserOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteUser(DeleteUserOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified IAM user. Unlike the Amazon Web Services Management Console, when you delete a user programmatically, you must delete the items attached to the user manually, or the deletion fails. For more information, see Deleting an IAM user. Before attempting to delete a user, remove the following items: Password (DeleteLoginProfile) Access keys (DeleteAccessKey) Signing certificate (DeleteSigningCertificate) SSH public key (DeleteSSHPublicKey) Git credentials (DeleteServiceSpecificCredential) Multi-factor authentication (MFA) device (DeactivateMFADevice, DeleteVirtualMFADevice) Inline policies (DeleteUserPolicy) Attached managed policies (DetachUserPolicy) Group memberships (RemoveUserFromGroup)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Users.DeleteUser(new DeleteUserOperationRequest
    {
        Body = new ActionDeleteUserRequest { UserName = "some example string" },
    });
}
catch (ApiException<DeleteUserError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Users.DeleteUserAsResult(new DeleteUserOperationRequest
{
    Body = new ActionDeleteUserRequest { UserName = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteUserOperationRequest](src/AmazonIam/Requests/Users/DeleteUserOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[DeleteUserError](src/AmazonIam/Errors/DeleteUserError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteUserError&gt;&gt; DeleteUserAsResult(DeleteUserOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetUser(GetUserOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about the specified IAM user, including the user's creation date, path, unique ID, and ARN. If you do not specify a user name, IAM determines the user name implicitly based on the Amazon Web Services access key ID used to sign the request to this operation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Users.GetUser(new GetUserOperationRequest { Body = new ActionGetUserRequest() });
}
catch (ApiException<GetUserError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Users.GetUserAsResult(new GetUserOperationRequest { Body = new ActionGetUserRequest() });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetUserOperationRequest](src/AmazonIam/Requests/Users/GetUserOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[GetUserError](src/AmazonIam/Errors/GetUserError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetUserError&gt;&gt; GetUserAsResult(GetUserOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListUsers(ListUsersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the IAM users that have the specified path prefix. If no path prefix is specified, the operation returns all users in the Amazon Web Services account. If there are none, the operation returns an empty list. IAM resource-listing operations return a subset of the available attributes for the resource. This operation does not return the following attributes, even though they are an attribute of the returned object: PermissionsBoundary Tags To view all of the information for a user, see GetUser. You can paginate the results using the MaxItems and Marker parameters.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Users.ListUsers(new ListUsersOperationRequest { Body = new ActionListUsersRequest() });
}
catch (ApiException<ListUsersError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Users.ListUsersAsResult(new ListUsersOperationRequest
{
    Body = new ActionListUsersRequest(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListUsersOperationRequest](src/AmazonIam/Requests/Users/ListUsersOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[ListUsersError](src/AmazonIam/Errors/ListUsersError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListUsersError&gt;&gt; ListUsersAsResult(ListUsersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RemoveUserFromGroup2(RemoveUserFromGroup2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes the specified user from the specified group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Users.RemoveUserFromGroup2(new RemoveUserFromGroup2Request
    {
        Body = new ActionRemoveUserFromGroupRequest
        {
            GroupName = "some example string",
            UserName = "some example string",
        },
    });
}
catch (ApiException<RemoveUserFromGroup2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Users.RemoveUserFromGroup2AsResult(new RemoveUserFromGroup2Request
{
    Body = new ActionRemoveUserFromGroupRequest { GroupName = "some example string", UserName = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RemoveUserFromGroup2Request](src/AmazonIam/Requests/Users/RemoveUserFromGroup2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[RemoveUserFromGroup2Error](src/AmazonIam/Errors/RemoveUserFromGroup2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, RemoveUserFromGroup2Error&gt;&gt; RemoveUserFromGroup2AsResult(RemoveUserFromGroup2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task TagUser(TagUserOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds one or more tags to an IAM user. If a tag with the same key name already exists, then that tag is overwritten with the new value. A tag consists of a key name and an associated value. By assigning tags to your resources, you can do the following: Administrative grouping and discovery - Attach tags to resources to aid in organization and search. For example, you could search for all resources with the key name Project and the value MyImportantProject. Or search for all resources with the key name Cost Center and the value 41200. Access control - Include tags in IAM identity-based and resource-based policies. You can use tags to restrict access to only an IAM requesting user that has a specified tag attached. You can also restrict access to only those resources that have a certain tag attached. For examples of policies that show how to use tags to control access, see Control access using IAM tags in the IAM User Guide. Cost allocation - Use tags to help track which individuals and teams are using which Amazon Web Services resources. If any one of the tags is invalid or if you exceed the allowed maximum number of tags, then the entire request fails and the resource is not created

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Users.TagUser(new TagUserOperationRequest
    {
        Body = new ActionTagUserRequest
        {
            UserName = "some example string",
            Tags = [new Tag { Key = "some example string", Value = "some example string" }],
        },
    });
}
catch (ApiException<TagUserError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Users.TagUserAsResult(new TagUserOperationRequest
{
    Body = new ActionTagUserRequest
    {
        UserName = "some example string",
        Tags = [new Tag { Key = "some example string", Value = "some example string" }],
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TagUserOperationRequest](src/AmazonIam/Requests/Users/TagUserOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[TagUserError](src/AmazonIam/Errors/TagUserError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, TagUserError&gt;&gt; TagUserAsResult(TagUserOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UntagUser(UntagUserOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes the specified tags from the user. For more information about tagging, see Tagging IAM resources in the IAM User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Users.UntagUser(new UntagUserOperationRequest
    {
        Body = new ActionUntagUserRequest { UserName = "some example string", TagKeys = ["some example string"] },
    });
}
catch (ApiException<UntagUserError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Users.UntagUserAsResult(new UntagUserOperationRequest
{
    Body = new ActionUntagUserRequest { UserName = "some example string", TagKeys = ["some example string"] },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UntagUserOperationRequest](src/AmazonIam/Requests/Users/UntagUserOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[UntagUserError](src/AmazonIam/Errors/UntagUserError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UntagUserError&gt;&gt; UntagUserAsResult(UntagUserOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateUser(UpdateUserOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the name and/or the path of the specified IAM user. You should understand the implications of changing an IAM user's path or name. For more information, see Renaming an IAM user and Renaming an IAM group in the IAM User Guide. To change a user name, the requester must have appropriate permissions on both the source object and the target object. For example, to change Bob to Robert, the entity making the request must have permission on Bob and Robert, or must have permission on all (*). For more information about permissions, see Permissions and policies.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Users.UpdateUser(new UpdateUserOperationRequest
    {
        Body = new ActionUpdateUserRequest { UserName = "some example string" },
    });
}
catch (ApiException<UpdateUserError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Users.UpdateUserAsResult(new UpdateUserOperationRequest
{
    Body = new ActionUpdateUserRequest { UserName = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateUserOperationRequest](src/AmazonIam/Requests/Users/UpdateUserOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[UpdateUserError](src/AmazonIam/Errors/UpdateUserError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UpdateUserError&gt;&gt; UpdateUserAsResult(UpdateUserOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## VirtualMfaDeviceApi

> Source: [VirtualMfaDeviceApi](src/AmazonIam/Api/VirtualMfaDeviceApi.cs)

<details>
<summary><code>Task CreateVirtualMfaDevice(CreateVirtualMfaDeviceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new virtual MFA device for the Amazon Web Services account. After creating the virtual MFA, use EnableMFADevice to attach the MFA device to an IAM user. For more information about creating and working with virtual MFA devices, see Using a virtual MFA device in the IAM User Guide. For information about the maximum number of MFA devices you can create, see IAM and STS quotas in the IAM User Guide. The seed information contained in the QR code and the Base32 string should be treated like any other secret access information. In other words, protect the seed information as you would your Amazon Web Services access keys or your passwords. After you provision your virtual device, you should ensure that the information is destroyed following secure procedures.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.VirtualMfaDeviceApi.CreateVirtualMfaDevice(new CreateVirtualMfaDeviceOperationRequest
    {
        Body = new ActionCreateVirtualMfaDeviceRequest { VirtualMfaDeviceName = "some example string" },
    });
}
catch (ApiException<CreateVirtualMfaDeviceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.VirtualMfaDeviceApi.CreateVirtualMfaDeviceAsResult(new CreateVirtualMfaDeviceOperationRequest
{
    Body = new ActionCreateVirtualMfaDeviceRequest { VirtualMfaDeviceName = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateVirtualMfaDeviceOperationRequest](src/AmazonIam/Requests/VirtualMfaDeviceApi/CreateVirtualMfaDeviceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[CreateVirtualMfaDeviceError](src/AmazonIam/Errors/CreateVirtualMfaDeviceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateVirtualMfaDeviceError&gt;&gt; CreateVirtualMfaDeviceAsResult(CreateVirtualMfaDeviceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteVirtualMfaDevice(DeleteVirtualMfaDeviceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a virtual MFA device. You must deactivate a user's virtual MFA device before you can delete it. For information about deactivating MFA devices, see DeactivateMFADevice.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.VirtualMfaDeviceApi.DeleteVirtualMfaDevice(new DeleteVirtualMfaDeviceOperationRequest
    {
        Body = new ActionDeleteVirtualMfaDeviceRequest { SerialNumber = "some example string" },
    });
}
catch (ApiException<DeleteVirtualMfaDeviceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.VirtualMfaDeviceApi.DeleteVirtualMfaDeviceAsResult(new DeleteVirtualMfaDeviceOperationRequest
{
    Body = new ActionDeleteVirtualMfaDeviceRequest { SerialNumber = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteVirtualMfaDeviceOperationRequest](src/AmazonIam/Requests/VirtualMfaDeviceApi/DeleteVirtualMfaDeviceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[DeleteVirtualMfaDeviceError](src/AmazonIam/Errors/DeleteVirtualMfaDeviceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteVirtualMfaDeviceError&gt;&gt; DeleteVirtualMfaDeviceAsResult(DeleteVirtualMfaDeviceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListVirtualMfaDevices(ListVirtualMfaDevicesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the virtual MFA devices defined in the Amazon Web Services account by assignment status. If you do not specify an assignment status, the operation returns a list of all virtual MFA devices. Assignment status can be Assigned, Unassigned, or Any. IAM resource-listing operations return a subset of the available attributes for the resource. For example, this operation does not return tags, even though they are an attribute of the returned object. To view tag information for a virtual MFA device, see ListMFADeviceTags. You can paginate the results using the MaxItems and Marker parameters.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.VirtualMfaDeviceApi.ListVirtualMfaDevices(new ListVirtualMfaDevicesOperationRequest
    {
        Body = new ActionListVirtualMfaDevicesRequest(),
    });
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.VirtualMfaDeviceApi.ListVirtualMfaDevicesAsResult(new ListVirtualMfaDevicesOperationRequest
{
    Body = new ActionListVirtualMfaDevicesRequest(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListVirtualMfaDevicesOperationRequest](src/AmazonIam/Requests/VirtualMfaDeviceApi/ListVirtualMfaDevicesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIam/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonIam/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, RawError&gt;&gt; ListVirtualMfaDevicesAsResult(ListVirtualMfaDevicesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

