Here is the `ReadMe.md` file with a summary of your `ClaimsPrincipal` extensions and links to their respective documentation files.

---

### **QuVian SharedLibrary - ClaimsPrincipal Extensions**
---
**Version:** 1.0
**Author:** QuVian SharedLibrary Development Team
**Last Updated:** March 2025

---

## **Overview**
This library provides a set of extension methods for `ClaimsPrincipal` to facilitate the extraction of specific claim values in a structured and fail-safe manner. These methods are designed to improve authentication handling by ensuring valid data extraction while handling missing or invalid claims appropriately.

The following extension methods are included:

### **Available Extensions**
| Extension Method | Description | Documentation |
|-----------------|-------------|--------------|
| `GetEmailId()` | Retrieves the `EmailId` as a `Guid` from the `ClaimsPrincipal` using `ClaimTypes.Email`. | [GetEmailId.md](./documentation/GetEmailId.md) |
| `GetEmployeeId()` | Retrieves the `EmployeeId` as a `Guid` from the `ClaimsPrincipal` using the `"employeeId"` claim. | [GetEmployeeId.md](./documentation/GetEmployeeId.md) |
| `GetIat()` | Retrieves the `iat` (Issued At) claim value as a `long` from the `ClaimsPrincipal`. | [GetIat.md](./documentation/GetIat.md) |
| `GetOrganizationId()` | Retrieves the `OrganizationId` as a `Guid` from the `ClaimsPrincipal` using the `"OrganizationId"` claim. | [GetOrganizationId.md](./documentation/GetOrganizationId.md) |
| `GetRefreshTokenVerifier()` | Retrieves the `RefreshTokenVerifier` as a `string` from the `ClaimsPrincipal`. | [GetRefreshTokenVerifier.md](./documentation/GetRefreshTokenVerifier.md) |
| `GetSessionId()` | Retrieves the `SessionId` as a `Guid` from the `ClaimsPrincipal` using the `"SessionId"` claim. | [GetSessionId.md](./documentation/GetSessionId.md) |
| `GetUserId()` | Retrieves the `UserId` as a `Guid` from the `ClaimsPrincipal` using the `"userId"` claim. | [GetUserId.md](./documentation/GetUserId.md) |

---

## **Installation**
To use these extensions, ensure you have referenced the `QuVian.SharedLibrary` in your project. These methods are available as extension methods and can be accessed directly from any `ClaimsPrincipal` instance.

```csharp
using System.Security.Claims;
using QuVian.SharedLibrary.Extensions.ClaimsPrincipalExtensions;
```

---

## **Usage**
These methods are designed for seamless integration into authentication and authorization workflows. They help developers extract commonly used claims while providing built-in validation and error handling.

For details on individual methods, see the documentation files linked above.

---

## **Feedback and Contributions**
For improvements, bug fixes, or additional feature requests, please submit an issue in the QuVian SharedLibrary GitHub repository or contact the development team.

---

This structure ensures that each extension method has its own documentation file inside the `documentation/` folder, maintaining clarity and organization. 🚀
