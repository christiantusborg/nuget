Here is the documentation for your C# interfaces and extension methods following the provided structure:

---

# **QuVian.SharedLibrary.Interfaces.Mappers - Mapping Interfaces**
**Version:** 1.0
**Author:** QuVian SharedLibrary Development Team
**Last Updated:** March 2025

## **Overview**
The `QuVian.SharedLibrary.Interfaces.Mappers` namespace provides generic interfaces and extensions for mapping objects between different representations. It includes interfaces for basic object mapping, updating existing objects, and dependency injection registration.

---

## **Interfaces and Extension Methods**

### **1. `IUpdateMapper<TInput, TOutput>`**
A generic interface for updating an existing output object based on an input object.

#### **Definition:**
```csharp
public interface IUpdateMapper<in TInput, TOutput> where TOutput : class
```

#### **Type Parameters:**
| Parameter  | Description |
|------------|-------------|
| `TInput`   | The input type used for mapping. |
| `TOutput`  | The output type that will be updated. |

#### **Methods:**
| Method | Description |
|--------|-------------|
| `void MapTo(TInput input, ref TOutput output);` | Updates the referenced `output` object using values from `input`. |

#### **Usage Example:**
```csharp
public class ExampleUpdateMapper : IUpdateMapper<Example, ExampleDto>
{
    public void MapTo(Example input, ref ExampleDto output)
    {
        output.Name = input.Name;
        output.ModifiedAt = DateTime.UtcNow;
    }
}
```

---

### **2. `IMapper<TInput, TOutput>`**
A generic interface for transforming an input object into an output object.

#### **Definition:**
```csharp
public interface IMapper<in TInput, out TOutput>
```

#### **Type Parameters:**
| Parameter  | Description |
|------------|-------------|
| `TInput`   | The input type used for mapping. |
| `TOutput`  | The output type returned after mapping. |

#### **Methods:**
| Method | Description |
|--------|-------------|
| `TOutput MapFrom(TInput input);` | Creates a new `TOutput` instance based on `TInput`. |

#### **Usage Example:**
```csharp
public class ExampleMapper : IMapper<Example, ExampleDto>
{
    public ExampleDto MapFrom(Example input)
    {
        return new ExampleDto { Id = input.Id, Name = input.Name };
    }
}
```

---

### **3. `IMapperMarker`**
A marker interface for identifying mapper-related services.

#### **Definition:**
```csharp
public interface IMapperMarker
{
    IServiceCollection Map(IServiceCollection services);
}
```

#### **Methods:**
| Method | Description |
|--------|-------------|
| `IServiceCollection Map(IServiceCollection services);` | Registers mapping services into the provided `IServiceCollection`. |

#### **Usage Example:**
```csharp
public class ExampleMapperRegistration : IMapperMarker
{
    public IServiceCollection Map(IServiceCollection services)
    {
        services.AddSingleton<IMapper<Example, ExampleDto>, ExampleMapper>();
        return services;
    }
}
```

---

### **4. `EndpointRouteBuilderExtensions`**
Provides extension methods for registering mapping services dynamically.

#### **Definition:**
```csharp
public static class EndpointRouteBuilderExtensions
```

#### **Methods:**
| Method | Description |
|--------|-------------|
| `IServiceCollection AddMappers(IServiceCollection services, params Type[] types);` | Scans and registers all mappers implementing `IMapperMarker` in the provided types. |

#### **Usage Example:**
```csharp
services.AddMappers(typeof(ExampleMapperRegistration));
```

---

## **Error Handling & Best Practices**
- Ensure that input objects are **not null** before mapping.
- Use `Debug.Assert(input != null, nameof(input) + " != null");` for safety.
- Implement `IMapperMarker` to ensure proper dependency injection configuration.
- Always validate the structure of mapped objects before returning.

---

## **Related Interfaces & Methods**
| Name | Description |
|------|-------------|
| `IMapper<TInput, TOutput>` | Converts an input object into an output object. |
| `IUpdateMapper<TInput, TOutput>` | Updates an existing object based on new data. |
| `IMapperMarker` | Registers mapping dependencies in DI containers. |
| `EndpointRouteBuilderExtensions.AddMappers()` | Registers all mapper implementations dynamically. |

---

## **Keywords**
Mapping, Object Transformation, Dependency Injection, Object Conversion, Mapping Interfaces, DTO Mapping, Service Collection, AutoMapper Alternative, Extension Methods.

---

## **Feedback and Contributions**
For improvements, bug fixes, or additional feature requests, please submit an issue in the **QuVian SharedLibrary** GitHub repository or contact the development team.

---
