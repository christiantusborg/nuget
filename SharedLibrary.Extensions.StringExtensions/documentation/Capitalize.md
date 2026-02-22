**Capitalize - String Capitalization Extension**
---
**- Back to ReadMe:** [ReadMe.md](./ReadMe.md)

**Version:** 1.0
**Author:** QuVian SharedLibrary Development Team
**Last Updated:** March 2025

---

### **Overview**
The `Capitalize` method is an extension method for `string` that ensures the first character is capitalized while preserving the rest of the string. It provides a culture-safe, efficient way to handle capitalization in various scenarios such as formatting user input, ensuring consistent display of names, and improving text readability.

---

### **Method Definition**
```csharp
public static string Capitalize(this string input)
```

### **Parameters**
| Parameter | Type | Description |
|-----------|------|-------------|
| `input` | `string` | The input string that needs capitalization. |

### **Returns**
Returns a new string where the first character is capitalized. If the input string is empty, it returns an empty string.

---

### **Exceptions**
| Exception | Condition |
|-----------|-----------|
| `ArgumentNullException` | Thrown if `input` is `null`. |

---

## **Usage Examples**

### **Example 1: Basic Capitalization**
```csharp
string name = "john";
string capitalized = name.Capitalize();
Console.WriteLine(capitalized); // Output: "John"
```

### **Example 2: Already Capitalized String**
```csharp
string title = "Manager";
string result = title.Capitalize();
Console.WriteLine(result); // Output: "Manager" (unchanged)
```

### **Example 3: Handling Empty Strings**
```csharp
string emptyString = "";
string result = emptyString.Capitalize();
Console.WriteLine(result == ""); // Output: True
```

### **Example 4: Handling Null Strings**
```csharp
try
{
    string? nullString = null;
    string result = nullString!.Capitalize();
}
catch (Exception ex)
{
    Console.WriteLine(ex.Message); // "Input string cannot be null."
}
```

---

## **Edge Cases Considered**
1. Works correctly for regular lowercase words (`"hello"` → `"Hello"`).
2. Handles already capitalized words without modification (`"Hello"` → `"Hello"`).
3. Returns an empty string when an empty string is passed.
4. Throws `ArgumentNullException` if `null` is passed.
5. Correctly capitalizes single-character strings (`"a"` → `"A"`).
6. Works correctly with non-alphabetic characters at the start (`".net"` → `".net"`).

---

## **Related Methods**
| Method | Description |
|--------|-------------|
| `ToLowerInvariant()` | Converts a string to lowercase using invariant culture. |
| `ToUpperInvariant()` | Converts a string to uppercase using invariant culture. |
| `TitleCase()` | Capitalizes the first letter of each word in a sentence. |

---

## **Keywords**
String Extension, Capitalization, Title Case, First Letter Uppercase, String Formatting, Text Processing, User Input Formatting.

---

## **Best Practices**
- Use this method to format user input consistently (e.g., names, titles, and labels).
- Avoid using it for multi-word strings; instead, use a title-casing approach if necessary.
- Ensure that `input` is not null before calling this method.

---

### **Feedback and Contributions**
For improvements, bug fixes, or additional feature requests, please submit an issue in the QuVian SharedLibrary GitHub repository or contact the development team.

---

### **Final Thoughts**
The `Capitalize` extension method provides a simple yet effective way to ensure proper capitalization in C#. Its built-in safeguards and efficient implementation make it a great addition for projects requiring consistent string formatting.

Would you like additional functionality, such as **title casing** or **handling multiple words**? 🚀
