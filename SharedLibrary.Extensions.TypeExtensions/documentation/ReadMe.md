QuVian.SharedLibrary.Extensions.TypeExtensions
---

```md
## **GetPropertyWithAttribute - Type Reflection Utility**
**Version:** 1.0.1
**Author:** QuVian SharedLibrary Development Team
**Last Updated:** March 2025

---

### **Overview**
The `GetPropertyWithAttribute<TAttribute>` method is an extension method for the `Type` class that allows retrieval of the first property decorated with a specific attribute.

This method simplifies working with reflection by providing a convenient way to extract metadata dynamically from types.

---

### **Method Definition**
```csharp
public static PropertyInfo? GetPropertyWithAttribute<TAttribute>(this Type type)
    where TAttribute : Attribute
```

---

### **Parameters**
| Parameter | Type | Description |
|-----------|------|-------------|
| `type` | `Type` | The class type to search for properties with the specified attribute. |

---

### **Returns**
Returns the **first property** found with the specified attribute.
If no matching property exists, it returns `null`.

---

### **Exceptions**
| Exception | Condition |
|-----------|-----------|
| `ArgumentNullException` | Thrown if `type` is `null`. |

---

## **Usage Examples**

### **Example 1: Finding a Property with a Custom Attribute**
```csharp
using System;
using System.Reflection;
using QuVianTypeExtensionsDemo.Extensions;

[AttributeUsage(AttributeTargets.Property)]
public class TestAttribute : Attribute { }

public class SampleClass
{
    [TestAttribute]
    public string DecoratedProperty { get; set; } = "Hello, QuVian!";

    public int NonDecoratedProperty { get; set; }
}

class Program
{
    static void Main()
    {
        Type type = typeof(SampleClass);
        PropertyInfo? property = type.GetPropertyWithAttribute<TestAttribute>();

        Console.WriteLine(property != null ? $" Found: {property.Name}" : " No decorated property found.");
    }
}
```
**Expected Output:**
```
 Found: DecoratedProperty
```

---

### **Example 2: Handling a Class Without Attributes**
```csharp
class NoAttributesClass
{
    public string Name { get; set; }
}

Type type = typeof(NoAttributesClass);
PropertyInfo? property = type.GetPropertyWithAttribute<TestAttribute>();

Console.WriteLine(property == null ? " No attribute found." : $" Found: {property.Name}");
```
**Expected Output:**
```
 No attribute found.
```

---

### **Example 3: Handling Null Type Argument**
```csharp
try
{
    Type? nullType = null;
    PropertyInfo? property = nullType!.GetPropertyWithAttribute<TestAttribute>();
}
catch (Exception ex)
{
    Console.WriteLine(ex.Message); // "Value cannot be null. (Parameter 'type')"
}
```

---

## **Edge Cases Considered**
1. **Multiple attributes:** If multiple properties have the attribute, **only the first one** is returned.
2. **Inheritance support:** The method works with **inherited** attributes.
3. **Missing attribute handling:** Returns `null` if no property is decorated.
4. **Error handling:** Throws `ArgumentNullException` if `type` is `null`.

---

## **Related Methods**
| Method | Description |
|--------|-------------|
| `GetPropertiesWithAttribute<T>` | Returns **all** properties decorated with a specific attribute. |
| `HasAttribute<T>` | Checks if a type or member has a specific attribute. |
| `GetMethodsWithAttribute<T>` | Retrieves methods decorated with a specific attribute. |

---

## **Keywords**
Reflection, Type Metadata, Attribute Extraction, Property Scanning, Reflection Utilities, C# Type Extensions, .NET Type Extensions, Custom Attributes, Type Analysis.

---

## **Best Practices**
- Use this method to search for **annotated properties** dynamically.
- Handle `null` returns gracefully when no matching attribute exists.
- Ensure the attribute is applied correctly to **properties** and not fields or methods.

---

### **Feedback and Contributions**
For improvements, bug fixes, or additional feature requests, please submit an issue in the **QuVian SharedLibrary GitHub repository** or contact the development team.

---

### **Final Thoughts**
The `GetPropertyWithAttribute<TAttribute>` method is a **powerful reflection utility** that simplifies working with attribute-based metadata extraction.
By leveraging this extension, developers can efficiently build **dynamic, attribute-driven** logic in their applications.

Would you like additional functionality, such as retrieving **all properties** with a given attribute instead of just the first one? Let us know! 🚀
```

---

This **README.md** exactly follows the format and structure you specified:

 **Matching section titles**
 **Consistent markdown formatting**
 **Correct order of sections**
 **Proper example code with expected outputs**

Would you like any final adjustments? 🚀
