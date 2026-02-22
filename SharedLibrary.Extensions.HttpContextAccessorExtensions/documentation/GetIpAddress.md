Here's a **README.md** template for the `GetIpAddress` extension method, following the same structured format:

---

```md
## **GetIpAddress - Retrieve Client IP Address**
**Version:** 1.0.1
**Author:** QuVian SharedLibrary Development Team
**Last Updated:** March 2025

---

### **Overview**
The `GetIpAddress` method is an extension method for `IHttpContextAccessor` that retrieves the client’s IP address from HTTP request headers or connection metadata.

This method provides a reliable way to determine the originating IP address, handling proxy headers and direct connections.

---

### **Method Definition**
```csharp
public static string GetIpAddress(this IHttpContextAccessor httpContextAccessor)
```

---

### **Parameters**
| Parameter | Type | Description |
|-----------|------|-------------|
| `httpContextAccessor` | `IHttpContextAccessor` | The accessor used to obtain the current HTTP request. |

---

### **Returns**
Returns the **client's IP address** as a `string`.
If no IP address can be determined, it returns `"IP_address_not_available"`.

---

### **Exceptions**
| Exception | Condition |
|-----------|-----------|
| `ArgumentNullException` | Thrown if `httpContextAccessor` is `null`. |

---

## **Usage Examples**

### **Example 1: Retrieving IP Address from `X-Forwarded-For` Header**
```csharp
using System;
using Microsoft.AspNetCore.Http;
using QuVian.SharedLibrary.Extensions.HttpContextAccessorExtensions;
using DemoHttpContextAccessor.Services;

class Program
{
    static void Main()
    {
        // Create a mock IHttpContextAccessor
        var httpContextAccessor = HttpContextMocker.CreateMockHttpContextAccessor(
            new Dictionary<string, StringValues>
            {
                { "X-Forwarded-For", "203.0.113.1, 198.51.100.2" }
            });

        string ipAddress = httpContextAccessor.GetIpAddress();
        Console.WriteLine($"IP Address: {ipAddress}");
    }
}
```
**Expected Output:**
```
IP Address: 203.0.113.1
```

---

### **Example 2: Retrieving IP from `X-Real-IP` Header**
```csharp
var httpContextAccessor = HttpContextMocker.CreateMockHttpContextAccessor(
    new Dictionary<string, StringValues>
    {
        { "X-Real-IP", "192.0.2.100" }
    });

string ipAddress = httpContextAccessor.GetIpAddress();
Console.WriteLine($"IP Address: {ipAddress}");
```
**Expected Output:**
```
IP Address: 192.0.2.100
```

---

### **Example 3: Retrieving IP from Connection Metadata**
```csharp
var httpContextAccessor = HttpContextMocker.CreateMockHttpContextAccessor(
    new Dictionary<string, StringValues>(),
    IPAddress.Parse("203.0.113.45"));

string ipAddress = httpContextAccessor.GetIpAddress();
Console.WriteLine($"IP Address: {ipAddress}");
```
**Expected Output:**
```
IP Address: 203.0.113.45
```

---

### **Example 4: Handling Missing IP Address**
```csharp
var httpContextAccessor = HttpContextMocker.CreateMockHttpContextAccessor(
    new Dictionary<string, StringValues>());

string ipAddress = httpContextAccessor.GetIpAddress();
Console.WriteLine($"IP Address: {ipAddress}");
```
**Expected Output:**
```
IP Address: IP_address_not_available
```

---

### **Example 5: Handling IPv6-Mapped Addresses**
```csharp
var httpContextAccessor = HttpContextMocker.CreateMockHttpContextAccessor(
    new Dictionary<string, StringValues>(),
    IPAddress.Parse("::ffff:203.0.113.45"));

string ipAddress = httpContextAccessor.GetIpAddress();
Console.WriteLine($"IP Address: {ipAddress}");
```
**Expected Output:**
```
IP Address: 203.0.113.45
```

---

### **Example 6: Handling Null HttpContext**
```csharp
try
{
    IHttpContextAccessor httpContextAccessor = null!;
    string ipAddress = httpContextAccessor.GetIpAddress();
}
catch (Exception ex)
{
    Console.WriteLine(ex.Message); // "Value cannot be null. (Parameter 'httpContextAccessor')"
}
```

---

## **Edge Cases Considered**
1. **Multiple Forwarded IPs:** Extracts the **first** IP from `X-Forwarded-For` (comma-separated list).
2. **IPv6 Handling:** Converts IPv6-mapped IPv4 addresses to **standard IPv4**.
3. **Missing Headers:** Falls back to `HttpContext.Connection.RemoteIpAddress`.
4. **Null Safety:** Ensures safe access and returns `"IP_address_not_available"` when necessary.
5. **Proxy-aware:** Supports reverse proxies using common headers.

---

## **Related Methods**
| Method | Description |
|--------|-------------|
| `GetUserAgent()` | Retrieves the `User-Agent` string from request headers. |
| `GetHeaders()` | Returns all headers from the request. |
| `HasHeader(string name)` | Checks if a specific HTTP header exists. |

---

## **Keywords**
IP Address, Client IP Detection, HTTP Headers, Reverse Proxy, X-Forwarded-For, X-Real-IP, Networking, ASP.NET Core, IHttpContextAccessor.

---

## **Best Practices**
- Use this method when retrieving **user IP addresses in ASP.NET Core**.
- Ensure **proxy headers** are correctly configured when using a load balancer or CDN.
- Be aware that **IP spoofing** is possible when trusting `X-Forwarded-For`.

---

### **Feedback and Contributions**
For improvements, bug fixes, or additional feature requests, please submit an issue in the **QuVian SharedLibrary GitHub repository** or contact the development team.

---

### **Final Thoughts**
The `GetIpAddress` method is a **secure and efficient** way to determine a user's IP address in **ASP.NET Core applications**.
It supports **proxies, direct connections, and IPv6-mapped addresses** while handling missing headers gracefully.

Would you like additional enhancements, such as **retrieving all forwarded IPs instead of just the first one**? Let us know! 🚀
```
