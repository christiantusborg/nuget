### **GetUserId - ClaimsPrincipal Extension**
---
**- Back to ReadMe:** [ReadMe.md](./ReadMe.md)

**Version:** 1.0
**Author:** QuVian SharedLibrary Development Team
**Last Updated:** March 2025

---

### **Overview**
The `GetUserId` method is an extension method for `ClaimsPrincipal`. It retrieves the `UserId` as a `Guid` from the claims using the `"userId"` claim type. This method provides a structured and fail-safe way to extract user identifiers while ensuring proper validation and handling of missing or invalid claims.

---

### **Method Definition**
```csharp
public static Guid GetUserId(this ClaimsPrincipal principal)
```

### **Parameters**
| Parameter  | Type               | Description                                         |
|------------|--------------------|-----------------------------------------------------|
| `principal` | `ClaimsPrincipal` | The instance from which the `UserId` claim is extracted. |

### **Returns**
Returns the parsed `Guid` value from the `"userId"` claim if present and valid. Otherwise, it returns `Guid.Empty`.

---

### **Exceptions**
| Exception | Condition |
|-----------|-----------|
| `ArgumentNullException` | Thrown if `principal` is `null`. |

---

## **Usage Examples**

### **Example 1: Retrieve a Valid UserId**
```csharp
var claims = new List<Claim> { new Claim("userId", "123e4567-e89b-12d3-a456-426614174000") };
var identity = new ClaimsIdentity(claims);
var principal = new ClaimsPrincipal(identity);

Guid userId = principal.GetUserId();
Console.WriteLine(userId); // Output: 123e4567-e89b-12d3-a456-426614174000
```

### **Example 2: Missing UserId Claim**
```csharp
var principal = new ClaimsPrincipal();
Guid userId = principal.GetUserId();
Console.WriteLine(userId == Guid.Empty); // Output: True
```

### **Example 3: Invalid UserId Claim Format**
```csharp
var claims = new List<Claim> { new Claim("userId", "invalid-guid") };
var identity = new ClaimsIdentity(claims);
var principal = new ClaimsPrincipal(identity);

Guid userId = principal.GetUserId();
Console.WriteLine(userId == Guid.Empty); // Output: True
```

### **Example 4: Handling Null Principal**
```csharp
try
{
    ClaimsPrincipal? principal = null;
    Guid userId = principal!.GetUserId();
}
catch (ArgumentNullException ex)
{
    Console.WriteLine(ex.Message); // Output: Value cannot be null. (Parameter 'principal')
}
```

---

## **Edge Cases Considered**
1. Correctly extracts a `Guid` if the claim exists and is valid.
2. Returns `Guid.Empty` if the claim is missing.
3. Returns `Guid.Empty` if the claim is not a valid `Guid` format.
4. Throws `ArgumentNullException` when `principal` is `null`.

---

## **Related Methods**
| Method | Description |
|--------|-------------|
| `FindFirst(string)` | Finds the first claim with a specific claim type. |
| `HasClaim(string, string)` | Determines whether a claim exists. |
| `GetOrganizationId()` | Retrieves the organization ID from claims. |

---

## **Keywords**
ClaimsPrincipal, Extension Method, Claims, Authentication, User Identity, User Claim, Guid Extraction.

---

## **Best Practices**
- Always ensure that the `"userId"` claim is stored in a valid `Guid` format when using this method.
- Use this method when working with authentication systems that rely on user identifiers.
- Handle `Guid.Empty` properly when the claim is not found.

---

### **Feedback and Contributions**
For improvements, bug fixes, or additional feature requests, please submit an issue in the QuVian SharedLibrary GitHub repository or contact the development team.

---

### **Final Thoughts**
The `GetUserId` extension method provides a robust and reliable way to retrieve a user identifier from a `ClaimsPrincipal`. Its built-in safeguards ensure consistent and secure extraction in authentication systems.

Would you like additional functionality, such as **retrieving other user-specific claims** or **validating user roles**? 🚀
