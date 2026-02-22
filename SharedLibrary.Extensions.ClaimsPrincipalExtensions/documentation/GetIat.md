### **GetIat - ClaimsPrincipal Extension**
---
**- Back to ReadMe:** [ReadMe.md](./ReadMe.md)

**Version:** 1.0
**Author:** QuVian SharedLibrary Development Team
**Last Updated:** March 2025

---

### **Overview**
The `GetIat` method is an extension method for `ClaimsPrincipal`. It retrieves the `iat` (Issued At) claim as a `long`, typically used in JWTs to indicate when the token was issued. This method ensures proper extraction and conversion while handling invalid or missing claims gracefully.

---

### **Method Definition**
```csharp
public static long GetIat(this ClaimsPrincipal principal)
```

### **Parameters**
| Parameter  | Type               | Description                                         |
|------------|--------------------|-----------------------------------------------------|
| `principal` | `ClaimsPrincipal` | The instance from which the `iat` claim is extracted. |

### **Returns**
Returns the `iat` value as a `long` if present and valid. Otherwise, it returns `0`.

---

### **Exceptions**
| Exception | Condition |
|-----------|-----------|
| `ArgumentNullException` | Thrown if `principal` is `null`. |

---

## **Usage Examples**

### **Example 1: Retrieve a Valid 'iat' Claim**
```csharp
var claims = new List<Claim> { new Claim("iat", "1710682543") };
var identity = new ClaimsIdentity(claims);
var principal = new ClaimsPrincipal(identity);

long issuedAt = principal.GetIat();
Console.WriteLine(issuedAt); // Output: 1710682543
```

### **Example 2: Missing 'iat' Claim**
```csharp
var principal = new ClaimsPrincipal();
long issuedAt = principal.GetIat();
Console.WriteLine(issuedAt == 0); // Output: True
```

### **Example 3: Invalid 'iat' Claim Format**
```csharp
var claims = new List<Claim> { new Claim("iat", "invalid-number") };
var identity = new ClaimsIdentity(claims);
var principal = new ClaimsPrincipal(identity);

long issuedAt = principal.GetIat();
Console.WriteLine(issuedAt == 0); // Output: True
```

### **Example 4: Handling Null Principal**
```csharp
try
{
    ClaimsPrincipal? principal = null;
    long issuedAt = principal!.GetIat();
}
catch (ArgumentNullException ex)
{
    Console.WriteLine(ex.Message); // Output: Value cannot be null. (Parameter 'principal')
}
```

---

## **Edge Cases Considered**
1. Correctly extracts an `iat` value if the claim exists and is a valid `long`.
2. Returns `0` if the claim is missing.
3. Returns `0` if the claim is not a valid `long` format.
4. Throws `ArgumentNullException` when `principal` is `null`.

---

## **Related Methods**
| Method | Description |
|--------|-------------|
| `FindFirst(string)` | Finds the first claim with a specific claim type. |
| `HasClaim(string, string)` | Determines whether a claim exists. |
| `GetExpirationTime()` | Retrieves the token expiration time claim. |

---

## **Keywords**
ClaimsPrincipal, Extension Method, Claims, JWT, Issued At, Authentication, Unix Timestamp Extraction.

---

## **Best Practices**
- Ensure that the `"iat"` claim is stored as a valid Unix timestamp (seconds since epoch).
- Use this method when working with JWT authentication to validate token issuance time.
- Handle `0` properly when the claim is not found.

---

### **Feedback and Contributions**
For improvements, bug fixes, or additional feature requests, please submit an issue in the QuVian SharedLibrary GitHub repository or contact the development team.

---

### **Final Thoughts**
The `GetIat` extension method simplifies retrieving the issued-at timestamp from a `ClaimsPrincipal`. With built-in safeguards, it ensures reliable extraction of Unix timestamps in authentication systems.

Would you like additional functionality, such as **converting the timestamp to DateTime** or **retrieving other JWT-specific claims**? 🚀
