# Code Review Changes

This document records every change made during the code review across all packages in the SharedLibrary Nuget mono-repo.

---

## Summary Table

| Package | Changes | Severities |
|---|---|---|
| SharedLibrary.Basics.SuccessOrFailures | 9 | CRITICAL x4, HIGH x3, LOW x2 |
| SharedLibrary.Basics.Dispatchers | 3 | CRITICAL x1, HIGH x1, MEDIUM x1 |
| SharedLibrary.Basics.LogInterceptors | 2 | CRITICAL x1, LOW x1 |
| SharedLibrary.Dispatchers.Pipelines.AuditLogs | 2 | HIGH x1, LOW x1 |
| SharedLibrary.Dispatchers.Pipelines.OutboxingCommandResults | 5 | CRITICAL x1, HIGH x1, MEDIUM x2, LOW x1 |
| SharedLibrary.Endpoints.Attributes.Deprecations | 4 | HIGH x1, MEDIUM x2, LOW x1 |
| SharedLibrary.Endpoints.Essentials | 4 | CRITICAL x1, HIGH x1, LOW x2 |
| SharedLibrary.Endpoints.Hateoas | 1 | HIGH x1 |
| SharedLibrary.Extensions.Swagger | 1 | HIGH x1 |
| SharedLibrary.Extensions.MemoryStreams.Cryptography | 1 | HIGH x1 |
| SharedLibrary.Extensions.Strings.ComputeHashs | 1 | MEDIUM x1 |
| SharedLibrary.Extensions.Strings.Cryptography | 4 | MEDIUM x3, LOW x1 |
| SharedLibrary.Helpers.Cryptography.Passwords | 2 | HIGH x1, MEDIUM x1 |
| SharedLibrary.MultiTenancy | 1 | MEDIUM x1 |
| SharedLibrary.Validations | 3 | CRITICAL x1, HIGH x1, LOW x1 |
| SharedLibrary.Pipelines.Validations | 2 | MEDIUM x1, LOW x1 |
| SharedLibrary.Repositories.Specifications | 1 | CRITICAL x1 |
| SharedLibrary.Basics.AssemblyMarkers | 1 | HIGH x1 |
| SharedLibrary.Basics.DataClassifications | 1 | LOW x1 |
| SharedLibrary.Interfaces | 1 | HIGH x1, LOW x1 |
| All .csproj files - Metadata | 1 | LOW x1 |

---

## SharedLibrary.Basics.SuccessOrFailures

### Exceptions/SuccessOrFailureException.cs - CRITICAL

Reason: Inherited from `Exception` despite never being thrown. `Exception.Data` is an untyped `Hashtable` causing boxing and unsafe casts. `Microsoft.AspNetCore.Http` coupling introduced an unnecessary dependency.

**Before:**
```csharp
using Microsoft.AspNetCore.Http;
public sealed class SuccessOrFailureException : Exception
{
    public SuccessOrFailureException(object? result, string? message, int statusCode = StatusCodes.Status400BadRequest)
        : base(message)
    {
        Data.Add("Result", result);
        Data.Add("Message", message);
        Data.Add("HttpStatusCode", statusCode);
    }
}
```

**After:**
```csharp
public sealed class SuccessOrFailureException
{
    public SuccessOrFailureException(object? result, string? message, int statusCode = 400)
    {
        Result = result; Message = message; HttpStatusCode = statusCode;
    }
    public object? Result { get; }
    public string? Message { get; }
    public int HttpStatusCode { get; }
}
```

---

### SuccessOrFailure.cs - HIGH

Reason: `GetFaulted()` used the null-forgiving operator on a field that is `null` when `IsSuccess=true`. `SuppressMessage` hid real null validation issues.

**Before:**
```csharp
[SuppressMessage("CA1062")]
public SuccessOrFailure(SuccessOrFailureException successOrFailureException)
{
    faulted = successOrFailureException;
    IsSuccess = false;
}
public SuccessOrFailureException GetFaulted() => faulted!;
```

**After:**
```csharp
public SuccessOrFailure(SuccessOrFailureException successOrFailureException)
{
    ArgumentNullException.ThrowIfNull(successOrFailureException);
    faulted = successOrFailureException;
    IsSuccess = false;
}
public SuccessOrFailureException GetFaulted()
{
    if (IsSuccess)
        throw new InvalidOperationException("Cannot retrieve a failure on a successful result.");
    return faulted!;
}
```

---

### Helpers/SuccessOrFailureAssistantMessage.cs - LOW

Reason: Plain class with all init-only properties is a value object. Using `record` gives structural equality for free.

**Before:**
```csharp
public class SuccessOrFailureAssistantMessage { ... }
```

**After:**
```csharp
public sealed record SuccessOrFailureAssistantMessage { ... }
```

---

### Extensions/SuccessOrFailureHttpSafeResponse.cs - CRITICAL (new file)

Reason: `CommandValues` (the full request object) could be serialized into the HTTP response body, leaking PII or credentials. A dedicated safe response type ensures only safe fields are returned.

**After (new file):**
```csharp
internal sealed class SuccessOrFailureHttpSafeResponse
{
    public string? Message { get; init; }
    public int HttpStatusCode { get; init; }
}
```

---

### Extensions/SuccessOrFailureExceptionResultExtensions.cs - CRITICAL

Reason: `new JsonSerializerOptions()` was allocated on every error response (expensive). `Console.WriteLine` in library code pollutes host application output. `Debug.Assert` is stripped in Release builds and provided no runtime protection.

**Before:**
```csharp
var options = new JsonSerializerOptions();
try
{
    var result = GetExceptionResult(exception);
    Console.WriteLine($"Result: {result}");
    return Results.Json(result, options, statusCode: GetHttpStatusCode(exception));
}
catch { Console.WriteLine("error"); throw; }
```

**After:**
```csharp
private static readonly JsonSerializerOptions s_defaultJsonOptions = new();
// ...
return Results.Json(GetExceptionResult(exception), s_defaultJsonOptions, statusCode: GetHttpStatusCode(exception));
```

---

### Extensions/SuccessOrFailureResultExtensions.cs - CRITICAL

Reason: Static mutable `IServiceProvider` had no thread-visibility guarantee (`volatile` was missing). `Debug.Assert` is not executed in Release builds. Two uncached reflection calls per request caused unnecessary overhead. `Convert.ChangeType` was called on an already-typed value.

**Before:**
```csharp
private static IServiceProvider? s_serviceProvider;
Debug.Assert(s_serviceProvider != null, "Call Initialize first");
var props = typeof(TOutput).GetProperties();
var keyProp = typeof(TOutput).GetPropertyWithAttribute<KeyAttribute>();
var id = Convert.ChangeType(successOrFailure.success, typeof(TOutput));
```

**After:**
```csharp
private static volatile IServiceProvider? s_serviceProvider;
if (s_serviceProvider is null) throw new InvalidOperationException("Call Initialize first.");
private static class OutputTypeInfo<TOutput>
{
    public static readonly bool HasProperties = typeof(TOutput).GetProperties().Length > 0;
    public static readonly PropertyInfo? KeyProperty = typeof(TOutput).GetPropertyWithAttribute<KeyAttribute>();
}
// use OutputTypeInfo<TOutput>.HasProperties and OutputTypeInfo<TOutput>.KeyProperty
var result = successOrFailure.success!;
```

---

### Extensions/SuccessOrFailureGetRawExtensions.cs - HIGH

Reason: A method named `TryGet...` threw `ArgumentNullException` when `success` was null. This violates the Try pattern contract - Try methods must never throw.

**Before:**
```csharp
public static bool TryGetResponseRaw<T>(this SuccessOrFailure<T> successOrFailure, out T? responseRaw)
{
    if (!successOrFailure.IsSuccess) { responseRaw = default; return false; }
    if (successOrFailure.success is null) throw new ArgumentNullException(...);
    responseRaw = successOrFailure.success;
    return true;
}
```

**After:**
```csharp
public static bool TryGetResponseRaw<T>(this SuccessOrFailure<T> successOrFailure, out T? responseRaw)
{
    if (!successOrFailure.IsSuccess) { responseRaw = default; return false; }
    responseRaw = successOrFailure.success;
    return true;
}
```

---

### Helpers/SuccessOrFailureHelper.cs - HIGH

Reason: `new StackTrace().GetFrame(2)` is expensive and fragile under JIT inlining. `StringBuilder` for a 3-part string concatenation is unnecessary overhead.

**Before:**
```csharp
[SuppressMessage(...)]
public static SuccessOrFailure<T> Create(string message, int statusCodes = StatusCodes.Status400BadRequest)
{
    var stackTrace = new StackTrace();
    var frame = stackTrace.GetFrame(2);
    var origin = frame?.GetMethod()?.Name ?? "Unknown";
    var sb = new StringBuilder();
    sb.Append("Entity_"); sb.Append(entity.Name); sb.Append("_NotFound");
    ...
}
```

**After:**
```csharp
public static SuccessOrFailure<T> Create(string message, int statusCodes = StatusCodes.Status400BadRequest,
    [CallerMemberName] string callerMember = "")
{
    var successOrFailureError = new SuccessOrFailureException(message, callerMember, statusCodes);
    return new SuccessOrFailure<T>(successOrFailureError);
}
// string interpolation: $"Entity_{entity.Name}_NotFound"
```

---

### Helpers/SuccessOrFailureAssistant.cs - CRITICAL + LOW

Reason: `GetGenericTypeDefinition()` was called without first checking `IsGenericType` - this throws `InvalidOperationException` on non-generic types. The class was also missing the `sealed` modifier.

**Before:**
```csharp
public class SuccessOrFailureAssistant : ISuccessOrFailureAssistant
{
    public bool IsSuccessOrFailure<TResponse>()
    {
        var responseType = typeof(TResponse);
        return responseType.GetGenericTypeDefinition() == typeof(SuccessOrFailure<>);
    }
}
```

**After:**
```csharp
public sealed class SuccessOrFailureAssistant : ISuccessOrFailureAssistant
{
    public bool IsSuccessOrFailure<TResponse>()
    {
        var responseType = typeof(TResponse);
        return responseType.IsGenericType && responseType.GetGenericTypeDefinition() == typeof(SuccessOrFailure<>);
    }
}
```

---

### Extensions/SuccessOrFailureNothing.cs - LOW

Reason: Class was not sealed despite having no intended subclasses.

**Before:**
```csharp
public class SuccessOrFailureNothing;
```

**After:**
```csharp
public sealed class SuccessOrFailureNothing;
```

---

## SharedLibrary.Basics.Dispatchers

### Dispatcher.cs - MEDIUM

Reason: Error message referenced `Handle` but the actual method looked up by reflection is `HandleAsync`.

**Before:**
```csharp
throw new InvalidOperationException($"Type {type.Name} does not contain a 'Handle' method");
```

**After:**
```csharp
throw new InvalidOperationException($"Type {type.Name} does not contain a 'HandleAsync' method");
```

---

### DispatcherServiceCollectionExtensions.cs - CRITICAL

Reason: Service was registered as the concrete type `Dispatcher` instead of the interface `IDispatcher`. Consumers injecting `IDispatcher` would receive no resolution from the DI container.

**Before:**
```csharp
services.AddSingleton<Dispatcher>();
```

**After:**
```csharp
services.AddSingleton<IDispatcher, Dispatcher>();
```

---

### SearchCommand.cs - HIGH

Reason: The `Skip` property returned a negative value when `Page` was 0 or less, causing invalid database queries (negative OFFSET).

**Before:**
```csharp
public int Skip => (Page - 1) * PageLength;
```

**After:**
```csharp
public int Skip => Math.Max(0, (Page - 1) * PageLength);
```

---

## SharedLibrary.Basics.LogInterceptors

### LogInterceptorDefault.cs - CRITICAL (4 fixes)

Reason: Four separate issues were found in this file.

**Fix 1 - Dead assignment:** The second assignment immediately overwrote the valid anonymous object with a useless string, discarding the structured data.

**Before:**
```csharp
arguments[argumentsCount] = new { ... };
arguments[argumentsCount] = arguments.GetType().Name + "..."; // dead overwrite
```

**After:** Only the anonymous object assignment is kept.

---

**Fix 2 - Swallowed exception:** The `catch` block logged the exception but never rethrew it, silently swallowing exceptions and masking failures.

**Before:**
```csharp
catch (Exception ex) { _logger.LogCritical(ex, "..."); }
```

**After:**
```csharp
catch (Exception ex) { _logger.LogCritical(ex, "..."); throw; }
```

---

**Fix 3 - Open-generic reflection:** Static fields held `FieldInfo` for the open generic type `SuccessOrFailure<>`, which cannot be used to get field values from closed generic instances.

**Before:**
```csharp
private static readonly FieldInfo IsSuccessField = typeof(SuccessOrFailure<>).GetField("IsSuccess", ...);
// used as: IsSuccessField.GetValue(response)
```

**After:**
```csharp
response.GetType().GetField("IsSuccess", BindingFlags.NonPublic | BindingFlags.Instance)?.GetValue(response)
```

---

**Fix 4 - Visibility:** `IgnorePropertiesResolver` was declared `public` but is an internal implementation detail that should not be part of the public API.

**Before:**
```csharp
public class IgnorePropertiesResolver
```

**After:**
```csharp
internal class IgnorePropertiesResolver
```

---

### LogInterceptorDefaultLogLevelAttribute.cs - LOW

Reason: Malformed XML doc comment was missing the closing `>` on the closing param tag.

**Before:**
```csharp
<param name="logLevel">The log level.</param
```

**After:**
```csharp
<param name="logLevel">The log level.</param>
```

---

## SharedLibrary.Dispatchers.Pipelines.AuditLogs

### AuditLogPipelineBehaviour.cs - HIGH

Reason: The null-forgiving operator suppressed a real `NullReferenceException` risk when `claimsPrincipal` is null.

**Before:**
```csharp
claimsPrincipal!.GetUserId()
```

**After:**
```csharp
claimsPrincipal?.GetUserId()
```

---

### Models/AuditLog.cs - LOW

Reason: Double space in the class declaration. The class was also not sealed despite having no intended subclasses.

**Before:**
```csharp
public class AuditLog  : IEntity
```

**After:**
```csharp
public sealed class AuditLog : IEntity
```

---

## SharedLibrary.Dispatchers.Pipelines.OutboxingCommandResults

### OutboxingCommandResultPipelineBehaviour.cs - CRITICAL

Reason: `Debug.Assert` is not executed in Release builds, providing no runtime protection. `GetGenericArguments()[0]` was called without an `IsGenericType` guard, which throws on non-generic types.

**Before:**
```csharp
Debug.Assert(response != null, "response != null");
var innerType = response.GetType().GetGenericArguments()[0];
```

**After:**
```csharp
if (response is null) return response!;
if (!response.GetType().IsGenericType) return response;
var innerType = response.GetType().GetGenericArguments()[0];
```

---

### MessageQueueExcludePropertiesConverter.cs - HIGH

Reason: `Debug.Assert` is not executed in Release builds. A null value left the JSON object unclosed, producing malformed JSON output.

**Before:**
```csharp
Debug.Assert(value != null, "value != null");
```

**After:**
```csharp
if (value is null) { writer.WriteEndObject(); return; }
```

---

### OutboxAttribute.cs + OutboxingCommandResultExcludeAttribute.cs - LOW

Reason: Attribute classes were missing `AttributeUsage` declarations and were not sealed.

**Before:**
```csharp
public class OutboxAttribute : Attribute
```

**After:**
```csharp
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false)]
public sealed class OutboxAttribute : Attribute
```

---

### Models/OutboxingCommandResult.cs - MEDIUM

Reason: `CreatedAt` could be left unset (defaulting to `DateTime.MinValue`) without any compile-time warning, leading to silent data errors.

**Before:**
```csharp
public DateTime CreatedAt { get; set; }
```

**After:**
```csharp
public required DateTime CreatedAt { get; set; }
```

---

### ServiceCollectionExtensions.cs - MEDIUM

Reason: The generic type parameter `TAsymmetricOutboxingCommandResultsEncryptionService` was declared on the method but never used in the method body.

**Before:**
```csharp
public static IServiceCollection AddPipelineBehavioursOutboxingCommandResults<TAsymmetricOutboxingCommandResultsEncryptionService>(...)
```

**After:**
```csharp
public static IServiceCollection AddPipelineBehavioursOutboxingCommandResults(...)
```

---

## SharedLibrary.Endpoints.Attributes.Deprecations

### DeprecatedAttribute.cs - MEDIUM

Reason: Constructor parameter `DaysToEndOfLife` used PascalCase - C# naming conventions require camelCase for parameters. Properties used `internal set` where `init` is the correct modifier for immutable attribute properties.

**Before:**
```csharp
public DeprecatedAttribute(int year, int month, int day, int DaysToEndOfLife = 180)
public DateOnly DeprecatedDate { get; internal set; }
public DateOnly EndOfLifeDate { get; internal set; }
```

**After:**
```csharp
public DeprecatedAttribute(int year, int month, int day, int daysToEndOfLife = 180)
public DateOnly DeprecatedDate { get; init; }
public DateOnly EndOfLifeDate { get; init; }
```

---

### DeprecatedEndpointFilter.cs - HIGH (4 fixes)

Reason: `Debug.Assert` is not executed in Release builds. An empty default constructor served no purpose. Duplicate `Append` calls wrote the same header twice before the conditional block. The error string used underscores instead of spaces, producing an unfriendly message.

**Before:**
```csharp
public DeprecatedEndpointFilter() { }
public async ValueTask<object?> InvokeAsync(...)
{
    Debug.Assert(context != null, ...);
    context.HttpContext.Response.Headers.Append("x-Deprecated", "n/a");
    context.HttpContext.Response.Headers.Append("x-EndOfLife", "n/a");
    if (deprecatedAttr != null)
    {
        context.HttpContext.Response.Headers.Append("x-Deprecated", deprecatedAttr.DeprecatedDate...);
        context.HttpContext.Response.Headers.Append("x-EndOfLife", deprecatedAttr.EndOfLifeDate...);
        return Results.Problem("This_endpoint_has_been_deprecated_and_is_no_longer_available", ...);
    }
    Debug.Assert(next != null, ...);
    return await next(context);
}
```

**After:**
```csharp
public async ValueTask<object?> InvokeAsync(...)
{
    ArgumentNullException.ThrowIfNull(context);
    ArgumentNullException.ThrowIfNull(next);
    if (deprecatedAttr != null)
    {
        context.HttpContext.Response.Headers["x-Deprecated"] = deprecatedAttr.DeprecatedDate...;
        context.HttpContext.Response.Headers["x-EndOfLife"] = deprecatedAttr.EndOfLifeDate...;
        return Results.Problem("This endpoint has been deprecated and is no longer available", ...);
    }
    return await next(context).ConfigureAwait(false);
}
```

---

### EndpointV1SummaryDeprecated.cs - LOW

Reason: `String.Empty` uses the BCL type alias with uppercase S. The idiomatic C# form is `string.Empty` (lowercase).

**Before:**
```csharp
name = String.Empty;
```

**After:**
```csharp
name = string.Empty;
```

---

### ServiceCollectionExtensions.cs - MEDIUM

Reason: `IConfiguration` was accepted as a parameter but never used inside the method body, creating an unnecessary dependency for callers.

**Before:**
```csharp
public static IServiceCollection AddEndpointV1Deprecations(this IServiceCollection services, IConfiguration configuration)
```

**After:**
```csharp
public static IServiceCollection AddEndpointV1Deprecations(this IServiceCollection services)
```

---

## SharedLibrary.Endpoints.Essentials

### EndpointHasFileAppend.cs + EndpointHasFileOverwrite.cs - CRITICAL

Reason: The guard condition used `&&` (AND) so it only triggered when both conditions were true simultaneously. When `foundResult` was null, the null check alone should have been sufficient to return false. The correct operator is `||` (OR).

**Before:**
```csharp
if (foundResult is null && !interfaceType.IsAssignableFrom(foundResult))
```

**After:**
```csharp
if (foundResult is null || !interfaceType.IsAssignableFrom(foundResult))
```

---

### EndpointV1Adjunct.cs - HIGH

Reason: `Debug.Assert` is not executed in Release builds - a null service provider would silently proceed and cause a `NullReferenceException` later. `String.Empty` BCL alias used incorrect casing throughout.

**Before:**
```csharp
Debug.Assert(_serviceProvider != null, "No EndpointV1Adjunct.Initialize() called.");
// ... String.Empty throughout
```

**After:**
```csharp
if (_serviceProvider is null)
    throw new InvalidOperationException("No EndpointV1Adjunct.Initialize() called.");
// ... string.Empty throughout
```

---

### EndpointsAdjunctsSummary/EndpointAttributeSummery.cs - LOW (file rename)

Reason: Typo in both the filename and class name. "Summery" is not a word.

**Before:** `EndpointAttributeSummery.cs` / `public class EndpointAttributeSummery`

**After:** `EndpointAttributeSummary.cs` / `public class EndpointAttributeSummary`

---

### EndpointV1AdjunctServiceCollectionExtentions.cs - LOW (file rename)

Reason: Typo in the filename. "Extentions" should be "Extensions".

**Before:** `EndpointV1AdjunctServiceCollectionExtentions.cs`

**After:** `EndpointV1AdjunctServiceCollectionExtensions.cs`

---

## SharedLibrary.Endpoints.Hateoas

### HateoasLinksHelper.cs - HIGH

Reason: `Debug.Assert` is not executed in Release builds. A double slash appeared in the URL because the path already ended with `/` and another `/` was concatenated before the route segment.

**Before:**
```csharp
Debug.Assert(httpContextAccessor != null, ...);
Debug.Assert(httpContextAccessor.HttpContext != null, ...);
new HateoasLink(path + "/" + "/undelete", "undelete", "PUT")
```

**After:**
```csharp
ArgumentNullException.ThrowIfNull(httpContextAccessor);
if (httpContextAccessor.HttpContext is null)
    throw new InvalidOperationException("HttpContext is not available.");
new HateoasLink(path + "/undelete", "undelete", "PUT")
```

---

## SharedLibrary.Extensions.Swagger

### SwaggerDefaultValues.cs - HIGH

Reason: The dictionary indexer throws `KeyNotFoundException` if the response key is not present in the collection. `TryGetValue` is the safe alternative.

**Before:**
```csharp
var response = operation.Responses[responseKey];
```

**After:**
```csharp
if (!operation.Responses.TryGetValue(responseKey, out var response))
    continue;
```

---

## SharedLibrary.Extensions.MemoryStreams.Cryptography

### MemoryStreamCryptographyExtensions.cs - HIGH

Reason: `Aes` and `CryptoStream` are `IDisposable`. Without `using`, AES key material remained in memory beyond the necessary scope, creating a security risk.

**Before:**
```csharp
var aesAlg = Aes.Create();
var cryptoStream = new CryptoStream(...);
```

**After:**
```csharp
using var aesAlg = Aes.Create();
using var cryptoStream = new CryptoStream(...);
```

---

## SharedLibrary.Extensions.Strings.ComputeHashs

### StringExtensionComputeHash.cs - MEDIUM

Reason: `rawData` was passed directly to `Encoding.UTF8.GetBytes` without a null check, which would throw a `NullReferenceException` with no clear diagnostic message.

**Before:**
```csharp
public static string ComputeHash(this string rawData)
{
    using SHA256 sha256Hash = SHA256.Create();
```

**After:**
```csharp
public static string ComputeHash(this string rawData)
{
    ArgumentNullException.ThrowIfNull(rawData);
    using SHA256 sha256Hash = SHA256.Create();
```

---

## SharedLibrary.Extensions.Strings.Cryptography

### Interfaces/CryptographyKeyVault.cs - MEDIUM (2 fixes)

Reason: Old-style `using` block added unnecessary nesting. A missing dot in the filename string caused the wrong file to be loaded at runtime.

**Before:**
```csharp
using (RSA rsa = RSA.Create(2048)) { ... }
symmetric = await File.ReadAllTextAsync(keyName + "sym");
```

**After:**
```csharp
using var rsa = RSA.Create(2048);
symmetric = await File.ReadAllTextAsync(keyName + ".sym");
```

---

### SymmetricStringCryptographyExtensions.cs - MEDIUM

Reason: Generic type parameter `<T>` was declared on `SymmetricEncrypt<T>` but was never used anywhere in the method body.

**Before:**
```csharp
public static bool SymmetricEncrypt<T>(this string plainText, Type  type   ,out string? encryptedText)
```

**After:**
```csharp
public static bool SymmetricEncrypt(this string plainText, Type type, out string? encryptedText)
```

---

### AsymmetricStringCryptographyExtensions.cs - MEDIUM

Reason: Catch blocks inside `AsymmetricEncrypt` logged "Decryption error" - the wrong operation name in the error message.

**Before (inside AsymmetricEncrypt):**
```csharp
Console.WriteLine($"Decryption error: Cryptographic operation failed - {ce.Message}");
```

**After:**
```csharp
Console.WriteLine($"Encryption error: Cryptographic operation failed - {ce.Message}");
```

---

### HybridCryptography/HybridStringCryptography.cs - LOW

Reason: `Split(string[])` overload allocates an array on every call. The `char` overload with a count limit is more efficient.

**Before:**
```csharp
var encryptedTextSplit = encryptedText.Split("#");
```

**After:**
```csharp
var encryptedTextSplit = encryptedText.Split('#', 2);
```

---

## SharedLibrary.Helpers.Cryptography.Passwords

### PasswordGenerator.cs - MEDIUM (3 fixes)

Reason: `ArgumentOutOfRangeException` arguments were in the wrong order. `ToArray()` was called on every loop iteration causing unnecessary repeated allocations. Internal-only helper methods were declared `public`.

**Before:**
```csharp
throw new ArgumentOutOfRangeException("Password_length_must_be_at_least_" + options.MinimumLength + "_characters");
while (password.Length < length)
{
    char nextChar = GetRandomCharacter(availableCharacters.ToArray());
}
public bool EnsureMinimumPresence(...) { }
public char GetRandomCharacter(...) { }
```

**After:**
```csharp
throw new ArgumentOutOfRangeException(nameof(length), length, "Password length must be at least " + options.MinimumLength + " characters");
var characterArray = availableCharacters.ToArray();
while (password.Length < length)
{
    char nextChar = GetRandomCharacter(characterArray);
}
private bool EnsureMinimumPresence(...) { }
private char GetRandomCharacter(...) { }
```

---

### SaltGenerator.cs - HIGH

Reason: `RNGCryptoServiceProvider` is obsolete since .NET 6. `RandomNumberGenerator.Fill` is the modern replacement and avoids the `IDisposable` allocation overhead.

**Before:**
```csharp
using (var random = new RNGCryptoServiceProvider())
{
    random.GetBytes(salt);
}
```

**After:**
```csharp
RandomNumberGenerator.Fill(salt);
```

---

## SharedLibrary.MultiTenancy

### SessionCacheService.cs - MEDIUM

Reason: Two `await` calls inside an async library method were missing `ConfigureAwait(false)`, which can cause deadlocks in ASP.NET Classic or WinForms contexts.

**Before:**
```csharp
var sessionDeEncrypted = await hybridStringCryptography.HybridDecryptAsync(sessionEncrypted, typeof(SessionCacheResult));
var decryptedConnectionString = await hybridStringCryptography.HybridDecryptAsync(...);
```

**After:**
```csharp
var sessionDeEncrypted = await hybridStringCryptography.HybridDecryptAsync(sessionEncrypted, typeof(SessionCacheResult)).ConfigureAwait(false);
var decryptedConnectionString = await hybridStringCryptography.HybridDecryptAsync(...).ConfigureAwait(false);
```

---

## SharedLibrary.Validations

### ValidationsServicesExtension.cs - CRITICAL

Reason: `EmailAddressValidationRuleApplier` (the applier/consumer) was registered where `EmailAddressValidationRuleProvider` (the provider) was intended. The wrong class was added to the DI container, breaking email validation entirely.

**Before:**
```csharp
services.TryAddTransient(typeof(IValidationRuleProvider<>), typeof(EmailAddressValidationRuleApplier<>));
```

**After:**
```csharp
services.TryAddTransient(typeof(IValidationRuleProvider<>), typeof(EmailAddressValidationRuleProvider<>));
```

---

### RuleProviders/MinLengthLengthRuleProviders/MinLengthLengthValidationRuleApplier.cs - HIGH

Reason: The default value of `int.MaxValue` meant that if no `MinLengthAttribute` was found, the validation rule would require strings of at least 2,147,483,647 characters, effectively rejecting all input.

**Before:**
```csharp
_minLength = int.MaxValue;
```

**After:**
```csharp
_minLength = 1;
```

---

### Interfaces/ - naming fixes (3 files) - LOW

Reason: Interface names and file names used incorrect casing. C# convention requires PascalCase for interface names. Properties inside `IValidationFailure` used camelCase instead of PascalCase.

Files renamed:
- `IFormattedmessageplaceholdervalues.cs` -> `IFormattedMessagePlaceholderValues.cs` (interface name corrected)
- `IValidationfailure.cs` -> `IValidationFailure.cs` (interface name corrected, properties: `propertyName` -> `PropertyName`, `errorMessage` -> `ErrorMessage`, etc.)
- `IValidationfailures.cs` -> `IValidationFailures.cs` (interface name corrected)

---

## SharedLibrary.Pipelines.Validations

### IValidationFailure.cs + ValidationFailure.cs - MEDIUM

Reason: Properties used camelCase (`propertyName`, `errorMessage`) violating C# naming conventions for public members of interfaces and classes.

**Before (interface):**
```csharp
string propertyName { get; set; }
string errorMessage { get; set; }
object attemptedValue { get; set; }
IFormattedmessageplaceholdervalues FormattedMessagePlaceholderValues { get; set; }
```

**After:**
```csharp
string PropertyName { get; set; }
string ErrorMessage { get; set; }
object AttemptedValue { get; set; }
IFormattedMessagePlaceholderValues FormattedMessagePlaceholderValues { get; set; }
```

---

### IFormattedmessageplaceholdervalues.cs + Validationfailures.cs - LOW (file renames)

Reason: File and class names used incorrect casing, violating C# naming conventions.

Files renamed:
- `IFormattedmessageplaceholdervalues.cs` -> `IFormattedMessagePlaceholderValues.cs`
- `Validationfailures.cs` -> `ValidationFailures.cs`

---

## SharedLibrary.Repositories.Specifications

### DefaultGetSpecification.cs - CRITICAL

Reason: The soft-delete filter used `Operation.NotEqual` with `Value = null`, meaning it returned only records WHERE `DeletedAt IS NOT NULL` (i.e., deleted records). The logic was inverted - it should return non-deleted records where `DeletedAt` equals null.

**Before:**
```csharp
filters.Add(new Filter
{
    Operation = Operation.NotEqual, PropertyName = "DeletedAt", Value = null
});
```

**After:**
```csharp
filters.Add(new Filter
{
    Operation = Operation.Equals, PropertyName = "DeletedAt", Value = null
});
```

---

## SharedLibrary.Basics.AssemblyMarkers

### AssemblyMarkerAttribute.cs - HIGH

Reason: `AttributeTargets.ReturnValue` is for method return values, which makes no sense for an assembly marker attribute. The class was also unsealed, with a `SuppressMessage` hiding the CA1813 warning that was indicating the class should be sealed.

**Before:**
```csharp
[AttributeUsage(AttributeTargets.ReturnValue)]
[SuppressMessage("Performance", "CA1813:Avoid unsealed attributes")]
public class AssemblyMarkerAttribute : Attribute;
```

**After:**
```csharp
[AttributeUsage(AttributeTargets.Class)]
public sealed class AssemblyMarkerAttribute : Attribute;
```

---

## SharedLibrary.Basics.DataClassifications

### ClassificationAttribute.cs - LOW

Reason: The attribute class was not sealed. Sealing attributes is recommended by CA1813 since attribute inheritance is rarely intentional and has a small performance benefit at runtime.

**Before:**
```csharp
public class DataClassificationAttribute : Attribute
```

**After:**
```csharp
public sealed class DataClassificationAttribute : Attribute
```

---

## SharedLibrary.Interfaces

### SearchCommand.cs - HIGH + LOW

Reason: Same negative `Skip` bug as in `SharedLibrary.Basics.Dispatchers` - the property returned a negative value when `Page` was 0 or less, causing invalid database queries. An unused `using` directive for `System.Diagnostics.CodeAnalysis` was also present.

**Before:**
```csharp
using System.Diagnostics.CodeAnalysis;
public int Skip => (Page - 1) * PageLength;
```

**After:**
```csharp
public int Skip => Math.Max(0, (Page - 1) * PageLength);
```

---

## All .csproj files - Metadata

### Copyright encoding (9 files) - LOW

Reason: The copyright symbol was double-encoded as mojibake (`Â©` or `Ã‚Â©`) due to UTF-8 content being interpreted as Latin-1 during project creation.

**Before:**
```xml
<Copyright>Â© 2024 QuVian</Copyright>
```

**After:**
```xml
<Copyright>© 2024 QuVian</Copyright>
```

Affected packages:
- Basics.Dispatchers
- Basics.LogInterceptors
- Dispatchers.Pipelines.OutboxingCommandResults
- Endpoints.Attributes.Deprecations
- Extensions.Swagger
- Filters.Essentials
- Helpers.MockProviders
- Repositories.Specifications
- Validations
