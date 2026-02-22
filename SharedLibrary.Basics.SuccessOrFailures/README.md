## **SuccessOrFailure Extensions and Exception Handling in Minimal API**
**Version:** 1.0
**Author:** QuVian SharedLibrary Development Team
**Last Updated:** March 2025

### **Overview**
The `SuccessOrFailure<T>` pattern provides a structured way to handle success and failure cases in Minimal API applications. This documentation details various extension methods to work with `SuccessOrFailure<T>` objects and exceptions, ensuring clear and consistent error handling while integrating seamlessly with ASP.NET Core Minimal APIs.

---

## **1. SuccessOrFailureException - Structured Error Handling**
### **Definition**
The `SuccessOrFailureException` class extends `Exception`, encapsulating additional data such as the result, error message, and HTTP status code.

### **Class Definition**
```csharp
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

### **Usage Example**
```csharp
throw new SuccessOrFailureException("Invalid request", "An error occurred", StatusCodes.Status400BadRequest);
```

---

## **2. SuccessOrFailureExceptionResultExtensions - Converting Exceptions to API Responses**
### **Purpose**
Provides methods to convert `SuccessOrFailureException` instances into `IResult` responses for Minimal API endpoints.

### **Methods**
| Method | Description |
|--------|-------------|
| `ToResult()` | Converts an `SuccessOrFailureException` to an `IResult` response. |
| `ToResultMapped(IMapper<SuccessOrFailureException, IResult>)` | Uses a custom mapper to convert exceptions to responses. |

### **Method Definitions**
```csharp
public static class SuccessOrFailureExceptionResultExtensions
{
    public static IResult ToResult(this SuccessOrFailureException successOrFailureException)
        => successOrFailureException.ToResultMapped();

    public static IResult ToResultMapped(this SuccessOrFailureException successOrFailureException, IMapper<SuccessOrFailureException, IResult>? successOrFailureExceptionMapper = null)
    {
        var httpStatusCode = GetHttpStatusCode(successOrFailureException);
        var exceptionResult = GetExceptionResult(successOrFailureException);

        return successOrFailureExceptionMapper != null
            ? successOrFailureExceptionMapper.MapFrom(successOrFailureException)
            : Results.Json(exceptionResult, new JsonSerializerOptions(), null, httpStatusCode);
    }

    private static int GetHttpStatusCode(Exception exception) =>
        exception.Data.Contains("HttpStatusCode") ? (int)(exception.Data["HttpStatusCode"] ?? 500) : 500;

    private static object GetExceptionResult(Exception exception) =>
        exception.Data.Contains("Result") ? exception.Data["Result"] : new SuccessOrFailureNothing();
}
```

### **Usage Example**
```csharp
app.MapGet("/error", () =>
{
    var exception = new SuccessOrFailureException("Something went wrong", "Bad Request", StatusCodes.Status400BadRequest);
    return exception.ToResult();
});
```

---

## **3. SuccessOrFailure<T> - Handling Success and Failure Cases**
### **Definition**
`SuccessOrFailure<T>` is a generic wrapper that encapsulates successOrFailure a success value or an `SuccessOrFailureException`.

### **Class Definition**
```csharp
public class SuccessOrFailure<TSuccess>
{
    internal readonly bool IsSuccess;
    private readonly SuccessOrFailureException? faulted;
    internal readonly TSuccess? success;

    public SuccessOrFailure(SuccessOrFailureException successOrFailureException)
    {
        faulted = successOrFailureException;
        IsSuccess = false;
    }

    public SuccessOrFailure(TSuccess? success)
    {
        IsSuccess = true;
        this.success = success;
    }

    internal SuccessOrFailureException GetFaulted() => faulted!;
}
```

### **Usage Example**
```csharp
SuccessOrFailure<int> GetNumber(bool fail) =>
    fail ? new SuccessOrFailure<int>(new SuccessOrFailureException("Failed", "Error retrieving number")) : new SuccessOrFailure<int>(42);
```

---

## **4. SuccessOrFailureExtensionsMatch - Matching Success and Failure**
### **Purpose**
Provides the `Match` method to handle success or failure cases.

### **Method Definition**
```csharp
public static class SuccessOrFailureExtensionsMatch
{
    public static T Match<T, TSuccess>(this SuccessOrFailure<TSuccess> successOrFailure, Func<SuccessOrFailureException, T> faulted, Func<TSuccess, T> success)
    {
        ArgumentNullException.ThrowIfNull(successOrFailure);
        return successOrFailure.IsSuccess ? success(successOrFailure.success!) : faulted(successOrFailure.GetFaulted());
    }
}
```

### **Usage Example**
```csharp
var result = GetNumber(false).Match(
    faulted => "Error: " + faulted.Message,
    success => "Number: " + success
);
```

---

## **5. SuccessOrFailureResultExtensions - Converting SuccessOrFailure to API Results**
### **Purpose**
Converts `SuccessOrFailure<T>` instances into Minimal API `IResult` responses.

### **Methods**
| Method | Description |
|--------|-------------|
| `ToResult<TInput, TOutput>(IMapper<TInput, TOutput>)` | Converts a success value to a response. |
| `ToCreatedResult<TInput, TOutput>(IMapper<TInput, TOutput>)` | Converts a success value to a Created response. |

### **Method Definitions**
```csharp
public static class SuccessOrFailureResultExtensions
{
    public static IResult ToCreatedResult<TInput, TOutput>(this SuccessOrFailure<TInput> successOrFailure, IMapper<TInput, TOutput> mapper, IMapper<SuccessOrFailureException, IResult>? successOrFailureExceptionMapper = null) =>
        successOrFailure.ToResult(mapper, true, successOrFailureExceptionMapper);

    public static IResult ToResult<TInput, TOutput>(this SuccessOrFailure<TInput> successOrFailure, IMapper<TInput, TOutput> mapper, bool isCreated = false, IMapper<SuccessOrFailureException, IResult>? successOrFailureExceptionMapper = null)
    {
        if (!successOrFailure.IsSuccess)
            return successOrFailure.GetFaulted().ToResultMapped(successOrFailureExceptionMapper);

        var response = mapper.MapFrom(successOrFailure.success!);
        return isCreated ? Results.Created("/resource", response) : Results.Ok(response);
    }
}
```

### **Usage Example**
```csharp
app.MapPost("/create", (SuccessOrFailure<string> successOrFailure) =>
{
    return successOrFailure.ToCreatedResult(new StringToJsonMapper());
});
```

---

## **6. SuccessOrFailureHelper<T> - Predefined Error Responses**
### **Purpose**
Provides static methods for creating common error responses.

### **Methods**
| Method | Description |
|--------|-------------|
| `EntityNotFound(Type)` | Returns a 404 error if an entity is not found. |
| `EntityAlreadyExists(Type)` | Returns a 409 error if an entity already exists. |

### **Method Definition**
```csharp
public static class SuccessOrFailureHelper<T>
{
    public static SuccessOrFailure<T> EntityNotFound(Type entity) =>
        Create($"Entity {entity.Name} Not Found", StatusCodes.Status404NotFound);

    public static SuccessOrFailure<T> EntityAlreadyExists(Type entity) =>
        Create($"Entity {entity.Name} Already Exists", StatusCodes.Status409Conflict);

    public static SuccessOrFailure<T> Create(string message, int statusCodes) =>
        new SuccessOrFailure<T>(new SuccessOrFailureException(message, "Error", statusCodes));
}
```

### **Usage Example**
```csharp
var notFound = SuccessOrFailureHelper<string>.EntityNotFound(typeof(User));
```
