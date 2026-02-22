Project that provides an overview and links to each sub-documentation file in the `documentation` folder.

---

```md
# **QuVian SharedLibrary - HTTP Context Extensions**
**Version:** 1.0.1
**Author:** QuVian SharedLibrary Development Team
**Last Updated:** March 2025

---

## **Overview**
The **QuVian SharedLibrary - HTTP Context Extensions** provides utility methods to simplify working with `IHttpContextAccessor` in ASP.NET Core applications.
It includes powerful reflection-based and HTTP request handling extensions, ensuring easy access to essential request details such as **IP Address** and **User-Agent** headers.

These utilities support **reverse proxy handling, IPv6 compatibility, and safe header extraction** for **ASP.NET Core APIs and applications**.

---

## **Features**
✅ **Retrieve Client IP Address** from headers like `X-Forwarded-For`, `X-Real-IP`, or connection metadata.
✅ **Extract User-Agent Information** for detecting browser, device, or bot requests.
✅ **Safe Handling** of missing headers, null `HttpContext`, and unexpected request conditions.
✅ **Optimized for Reverse Proxies** by prioritizing `X-Forwarded-For`.
✅ **IPv6 Support** with conversion of **IPv6-mapped IPv4 addresses**.
✅ **Unit-Tested with xUnit & Moq** to ensure reliability and correctness.

---

## **Documentation**
Each extension method is documented in detail, including examples and best practices.

| Feature | Documentation |
|---------|--------------|
| **GetIpAddress** - Retrieve client IP address from HTTP request | [📄 GetIpAddress.md](documentation/GetIpAddress.md) |
| **GetUserAgent** - Extract User-Agent from request headers | [📄 GetUserAgent.md](documentation/GetUserAgent.md) |

---

## **Installation**
### **1. Install via NuGet**
```
dotnet add package QuVian.SharedLibrary.Extensions
```

### **2. Register IHttpContextAccessor in Dependency Injection**
```csharp
services.AddHttpContextAccessor();
```

### **3. Usage Example**
```csharp
using Microsoft.AspNetCore.Http;
using QuVian.SharedLibrary.Extensions.HttpContextAccessorExtensions;

public class MyService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public MyService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public void LogClientInfo()
    {
        string ipAddress = _httpContextAccessor.GetIpAddress();
        string userAgent = _httpContextAccessor.GetUserAgent();
        Console.WriteLine($"Client IP: {ipAddress}, User-Agent: {userAgent}");
    }
}
```

---

## **Contributing**
We welcome contributions!
To submit bug fixes, feature requests, or improvements, please create an issue or pull request in the **QuVian SharedLibrary GitHub repository**.

---

## **Feedback & Support**
For any questions, suggestions, or issues, please reach out to the **QuVian SharedLibrary Development Team**.

🚀 Happy coding with **QuVian SharedLibrary - HTTP Context Extensions**!
```

