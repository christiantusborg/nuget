### 📘 `QuVian.SharedLibrary.Helpers.MockProviders`

Mock-friendly abstractions for `DateTime.UtcNow` and `Guid.NewGuid()` — enabling testable, maintainable .NET code.

---

## ✨ Features

* ✅ **Mockable DateTime & Guid providers**
* ✅ Easily injected into services using **ASP.NET Core DI**
* ✅ Compatible with **unit testing** frameworks
* ✅ Integrated with [QuVian.SharedLibrary.Basics.LogInterceptors](https://www.nuget.org/packages/QuVian.SharedLibrary.Basics.LogInterceptors)
* ✅ Built for **.NET 9.0**

---

## 📦 Installation

Install via NuGet Package Manager:

```bash
dotnet add package QuVian.SharedLibrary.Helpers.MockProviders
```

Or use the Package Manager Console:

```powershell
Install-Package QuVian.SharedLibrary.Helpers.MockProviders
```

---

## 🔧 Usage

### 1. **Injecting `IDateTimeProvider` and `IGuidProvider`**

```csharp
public class MyService
{
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly IGuidProvider _guidProvider;

    public MyService(IDateTimeProvider dateTimeProvider, IGuidProvider guidProvider)
    {
        _dateTimeProvider = dateTimeProvider;
        _guidProvider = guidProvider;
    }

    public void DoSomething()
    {
        var now = _dateTimeProvider.UtcNow;
        var id = _guidProvider.NewId();

        // Use values in business logic
    }
}
```

### 2. **Registering in DI**

```csharp
services.AddSingleton<IDateTimeProvider, DateTimeProvider>();
services.AddSingleton<IGuidProvider, GuidProvider>();
```

---

## 🧪 Unit Testing Example

Use a mocking library like Moq:

```csharp
var mockDateTimeProvider = new Mock<IDateTimeProvider>();
mockDateTimeProvider.Setup(p => p.UtcNow).Returns(new DateTime(2025, 1, 1));

var mockGuidProvider = new Mock<IGuidProvider>();
mockGuidProvider.Setup(p => p.NewId()).Returns(Guid.Parse("00000000-0000-0000-0000-000000000000"));
```

---

## 📚 Related Packages

* [QuVian.SharedLibrary.Basics.LogInterceptors](https://www.nuget.org/packages/QuVian.SharedLibrary.Basics.LogInterceptors)

---

## 📄 License

This project is licensed under the [MIT License](LICENSE).

---

## 👥 Authors

**QuVian SharedLibrary Team**
© 2025 QuVian Aps. All rights reserved.

---

## 🔗 Repository

[Azure DevOps Repo](https://dev.azure.com/QuVian/SharedLibrary/_git/SharedLibrary.Helpers.MockProviders)

---

Let me know if you'd like a `CONTRIBUTING.md` or CI build badges added (e.g., from Azure Pipelines or GitHub Actions).
