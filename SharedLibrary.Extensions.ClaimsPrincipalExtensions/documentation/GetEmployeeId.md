### **GetEmployeeId - ClaimsPrincipal Extension**
---
**- Back to ReadMe:** [ReadMe.md](./ReadMe.md)

**Version:** 1.0
**Author:** QuVian SharedLibrary Development Team
**Last Updated:** March 2025

---

### **Overview**
The `GetEmployeeId` method is an extension method for `ClaimsPrincipal`. It retrieves the `EmployeeId` as a `Guid` from the claims using the `"employeeId"` claim type. This ensures a structured approach to extracting employee identifiers while handling invalid or missing claims gracefully.

---

### **Method Definition**
```csharp
public static Guid GetEmployeeId(this ClaimsPrincipal principal)
```

### **Parameters**
| Parameter  | Type               | Description                                         |
|------------|--------------------|-----------------------------------------------------|
| `principal` | `ClaimsPrincipal` | The instance from which the employee ID claim is extracted. |

### **Returns**
Returns the parsed `Guid` value from the `"employeeId"` claim if present and valid. Otherwise, it returns `Guid.Empty`.

---

### **Exceptions**
| Exception | Condition |
|-----------|-----------|
| `ArgumentNullException` | Thrown if `principal` is `null`. |

---

## **Usage Examples**

### **Example 1: Retrieve a Valid EmployeeId**
```csharp
var claims = new List<Claim> { new Claim("employeeId", "123e4567-e89b-12d3-a456-426614174000") };
var identity = new ClaimsIdentity(claims);
var principal = new ClaimsPrincipal(identity);

Guid employeeId = principal.GetEmployeeId();
Console.WriteLine(employeeId); // Output: 123e4567-e89b-12d3-a456-426614174000
```

### **Example 2: Missing EmployeeId Claim**
```csharp
var principal = new ClaimsPrincipal();
Guid employeeId = principal.GetEmployeeId();
Console.WriteLine(employeeId == Guid.Empty); // Output: True
```

### **Example 3: Invalid EmployeeId Claim Format**
```csharp
var claims = new List<Claim> { new Claim("employeeId", "invalid-guid") };
var identity = new ClaimsIdentity(claims);
var principal = new ClaimsPrincipal(identity);

Guid employeeId = principal.GetEmployeeId();
Console.WriteLine(employeeId == Guid.Empty); // Output: True
```

### **Example 4: Handling Null Principal**
```csharp
try
{
    ClaimsPrincipal? principal = null;
    Guid employeeId = principal!.GetEmployeeId();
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
ClaimsPrincipal, Extension Method, Claims, Authentication, Employee Claim, User Identity, Guid Extraction.

---

## **Best Practices**
- Always ensure that the `"employeeId"` claim is stored in a valid `Guid` format when using this method.
- Use this method when working with authentication systems that rely on employee identifiers.
- Handle `Guid.Empty` properly when the claim is not found.

---

### **Feedback and Contributions**
For improvements, bug fixes, or additional feature requests, please submit an issue in the QuVian SharedLibrary GitHub repository or contact the development team.

---

### **Final Thoughts**
The `GetEmployeeId` extension method provides a robust way to retrieve an employee identifier from a `ClaimsPrincipal`. With built-in safeguards, it ensures reliability and consistency in authentication systems.

Would you like additional functionality, such as **retrieving other claim types** or **handling alternative claim formats**? 🚀
