---

### **GetEmailId - ClaimsPrincipal Extension**
---
**- Back to ReadMe:** [ReadMe.md](./ReadMe.md)

**Version:** 1.0
**Author:** QuVian SharedLibrary Development Team
**Last Updated:** March 2025

---

### **Overview**
The `GetEmailId` method is an extension method for `ClaimsPrincipal`. It retrieves the `EmailId` as a `Guid` from the claims using `ClaimTypes.Email`. This provides a reliable way to extract an email identifier while ensuring proper validation and handling of invalid or missing claims.

---

### **Method Definition**
```csharp
public static Guid GetEmailId(this ClaimsPrincipal principal)
```

### **Parameters**
| Parameter  | Type               | Description                                         |
|------------|--------------------|-----------------------------------------------------|
| `principal` | `ClaimsPrincipal` | The instance from which the email claim is extracted. |

### **Returns**
Returns the parsed `Guid` value from the email claim if it is present and valid. Otherwise, it returns `Guid.Empty`.

---

### **Exceptions**
| Exception | Condition |
|-----------|-----------|
| `ArgumentNullException` | Thrown if `principal` is `null`. |

---

## **Usage Examples**

### **Example 1: Retrieve a Valid EmailId**
```csharp
var claims = new List<Claim> { new Claim(ClaimTypes.Email, "123e4567-e89b-12d3-a456-426614174000") };
var identity = new ClaimsIdentity(claims);
var principal = new ClaimsPrincipal(identity);

Guid emailId = principal.GetEmailId();
Console.WriteLine(emailId); // Output: 123e4567-e89b-12d3-a456-426614174000
```

### **Example 2: Missing Email Claim**
```csharp
var principal = new ClaimsPrincipal();
Guid emailId = principal.GetEmailId();
Console.WriteLine(emailId == Guid.Empty); // Output: True
```

### **Example 3: Invalid Email Claim Format**
```csharp
var claims = new List<Claim> { new Claim(ClaimTypes.Email, "invalid-guid") };
var identity = new ClaimsIdentity(claims);
var principal = new ClaimsPrincipal(identity);

Guid emailId = principal.GetEmailId();
Console.WriteLine(emailId == Guid.Empty); // Output: True
```

### **Example 4: Handling Null Principal**
```csharp
try
{
    ClaimsPrincipal? principal = null;
    Guid emailId = principal!.GetEmailId();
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
| `GetUserId()` | Retrieves the user ID from claims. |

---

## **Keywords**
ClaimsPrincipal, Extension Method, Claims, Authentication, Email Claim, User Identity, Guid Extraction.

---

## **Best Practices**
- Always ensure that email claims are stored in a valid `Guid` format when using this method.
- Use this method when working with authentication systems that rely on email as a unique identifier.
- Handle `Guid.Empty` properly when the claim is not found.

---

### **Feedback and Contributions**
For improvements, bug fixes, or additional feature requests, please submit an issue in the QuVian SharedLibrary GitHub repository or contact the development team.

---

### **Final Thoughts**
The `GetEmailId` extension method simplifies the extraction of an email identifier from a `ClaimsPrincipal`, providing a structured, validated, and fail-safe approach. Its defensive coding ensures reliability in authentication systems.

Would you like additional functionality, such as **retrieving other claim types** or **validating email formats**? 🚀
