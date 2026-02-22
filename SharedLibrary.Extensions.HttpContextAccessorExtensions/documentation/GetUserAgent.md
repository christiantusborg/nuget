Here's a **README.md** for the `GetUserAgent` extension method, following the same structured format:

---

```md
## **GetUserAgent - Retrieve User-Agent Header**
**Version:** 1.0.1
**Author:** QuVian SharedLibrary Development Team
**Last Updated:** March 2025

---

### **Overview**
The `GetUserAgent` method is an extension method for `IHttpContextAccessor` that retrieves the `User-Agent` header from an incoming HTTP request.

This method simplifies access to user-agent information, allowing applications to detect client platforms, browsers, and devices.

---

### **Method Definition**
```csharp
public static string GetUserAgent(this IHttpContextAccessor httpContextAccessor)
```

---

### **Parameters**
| Parameter | Type | Description |
|-----------|------|-------------|
| `httpContextAccessor` | `IHttpContextAccessor` | The accessor used to obtain the current HTTP request. |

---

### **Returns**
Returns the **User-Agent string** if available.
If the `User-Agent` header is missing, it returns `"No-User-Agent"`.

---

### **Exceptions**
| Exception | Condition |
|-----------|-----------|
| `ArgumentNullException` | Thrown if `httpContextAccessor` is `null`. |

---

## **Usage Examples**

### **Example 1: Retrieving User-Agent from Request Headers**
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
                { "User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64)" }
            });

        string userAgent = httpContextAccessor.GetUserAgent();
        Console.WriteLine($"User-Agent: {userAgent}");
    }
}
```
**Expected Output:**
```
User-Agent: Mozilla/5.0 (Windows NT 10.0; Win64; x64)
```

---

### **Example 2: Handling Missing User-Agent Header**
```csharp
var httpContextAccessor = HttpContextMocker.CreateMockHttpContextAccessor(
    new Dictionary<string, StringValues>());

string userAgent = httpContextAccessor.GetUserAgent();
Console.WriteLine($"User-Agent: {userAgent}");
```
**Expected Output:**
```
User-Agent: No-User-Agent
```

---

### **Example 3: Handling Null HttpContext**
```csharp
try
{
    IHttpContextAccessor httpContextAccessor = null!;
    string userAgent = httpContextAccessor.GetUserAgent();
}
catch (Exception ex)
{
    Console.WriteLine(ex.Message); // "Value cannot be null. (Parameter 'httpContextAccessor')"
}
```

---

## **Edge Cases Considered**
1. **Standard User-Agent Headers:** Retrieves correctly formatted user-agent strings.
2. **Missing Headers:** Returns `"No-User-Agent"` when the header is not present.
3. **Null Safety:** Ensures safe access and prevents null reference exceptions.
4. **Security Considerations:** Does not modify or process the user-agent string to prevent spoofing risks.

---

## **Related Methods**
| Method | Description |
|--------|-------------|
| `GetIpAddress()` | Retrieves the client's IP address from request headers or connection metadata. |
| `GetHeaders()` | Returns all headers from the request. |
| `HasHeader(string name)` | Checks if a specific HTTP header exists. |

---

## **Keywords**
User-Agent, HTTP Headers, Browser Detection, Device Detection, ASP.NET Core, IHttpContextAccessor, Client Identification.

---

## **Best Practices**
- Use this method to **log client information** for debugging and analytics.
- Be aware that **User-Agent strings can be spoofed** and should not be used for security decisions.
- Ensure graceful handling of missing headers to **avoid unexpected crashes**.

---

### **Feedback and Contributions**
For improvements, bug fixes, or additional feature requests, please submit an issue in the **QuVian SharedLibrary GitHub repository** or contact the development team.

---

### **Final Thoughts**
The `GetUserAgent` method is a **lightweight and reliable** way to retrieve the `User-Agent` string from an HTTP request.
It ensures **safe access**, **null handling**, and **fallback support** when no user-agent is provided.

Would you like additional enhancements, such as **parsing user-agent details into structured data**? Let us know! 🚀
```
