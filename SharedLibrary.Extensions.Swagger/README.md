# QuVian.SharedLibrary.Extensions.Swagger - Help Guide

Welcome to the **QuVian.SharedLibrary.Extensions.Swagger** help file. This guide provides detailed assistance for integrating and configuring the library in your .NET projects.

---

## 🧰 Purpose

This library is designed to simplify and enhance your Swagger/OpenAPI documentation in ASP.NET Core applications. It includes custom filters, schema enhancements, and metadata enrichment tools.

---

## 🛠️ Installation

### Using the .NET CLI:
```bash
dotnet add package QuVian.SharedLibrary.Extensions.Swagger
```

### Using Package Manager:
```powershell
Install-Package QuVian.SharedLibrary.Extensions.Swagger
```

---

## ⚙️ Configuration

### Register Services in `Program.cs` or `Startup.cs`

```csharp
services.AddSwaggerGen(options =>
{
    options.OperationFilter<SwaggerDefaultValues>();
    options.SchemaFilter<SwaggerExamplesFilter>();
    options.ParameterFilter<GuidParameterFilter>();
});

services.ConfigureOptions<ConfigureSwaggerOptions>();
```

---

## 🧩 Components Overview

### 🔐 `ConfigureSwaggerOptions`
Adds JWT Bearer security scheme to Swagger UI.
- Adds token header requirement.
- Automatically sets the security definition.

---

### 🔄 `GuidParameterFilter`
Ensures all `Guid` parameters are correctly shown as `uuid` in the Swagger schema.

---

### 📋 `SwaggerDefaultValues`
- Propagates metadata like descriptions and default values to Swagger documentation.
- Removes content types not supported by the API.

---

### 🧾 `SwaggerExamplesFilter`
Adds enum value descriptions directly to schema descriptions.
- Helps developers understand possible values for enum properties.

---

## ✅ Example Output in Swagger UI
- GUID parameters labeled as UUID
- Security scheme with Bearer token field
- Enum values with descriptions like `0=Ready, 1=Running, 2=Failed`
- Parameter fields auto-filled with default values where applicable

---

## 📦 Release Notes
**Version 1.0.0**
- Circular array navigation functionality
- ExecutionTimes for request deprecation tracking
- Swagger enhancements with security and schema filters

---

## 🔖 Tags
`swagger`, `openapi`, `aspnetcore`, `endpointfilters`, `deprecations`, `guids`, `enums`

---

## 📚 Documentation
Visit the [official documentation](https://quvian.com/docs/sharedlibrary) for full examples and updates.

---

## 🧑‍💻 Maintainers
**QuVian SharedLibrary Team** – Contact us via our [Git Repo](https://dev.azure.com/QuVian/SharedLibrary/_git/SharedLibrary.Extensions.Swagger).

---

## 📝 License
Licensed under the MIT License.

