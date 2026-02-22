## **GetCircularNext - Circular Array Navigation**
**Version:** 1.0  
**Author:** QuVian SharedLibrary Development Team  
**Last Updated:** March 2025

### **Overview**
The `GetCircularNext<T>` method is an extension method for arrays that enables circular navigation. When reaching the last element of an array, it loops back to the first element. This is useful for carousel navigation, cyclic animations, round-robin processing, and infinite scrolling lists.

---

### **Method Definition**
```csharp
public static T GetCircularNext<T>(this T[] array, int currentIndex)
```

### **Parameters**
| Parameter | Type | Description |
|-----------|------|-------------|
| `array` | `T[]` | The source array that contains the elements. |
| `currentIndex` | `int` | The index of the current element from which the next element is determined. |

### **Returns**
Returns the next element in the array. If the current index is the last element, it returns the first element.

---

### **Exceptions**
| Exception | Condition |
|-----------|-----------|
| `ArgumentNullException` | Thrown if `array` is `null`. |
| `InvalidOperationException` | Thrown if `array` is empty. |
| `ArgumentOutOfRangeException` | Thrown if `currentIndex` is negative or exceeds the last valid index. |

---

## **Usage Examples**

### **Example 1: Basic Circular Navigation**
```csharp
int[] numbers = { 10, 20, 30, 40 };
int next = numbers.GetCircularNext(2); // Current: 30, Next: 40
Console.WriteLine(next); // Output: 40
```

### **Example 2: Wrap Around from Last Element**
```csharp
string[] items = { "Red", "Green", "Blue" };
string nextColor = items.GetCircularNext(2); // Current: "Blue"
Console.WriteLine(nextColor); // Output: "Red"
```

### **Example 3: Handling Edge Cases**
```csharp
try
{
    int[] emptyArray = {};
    int result = emptyArray.GetCircularNext(0);
}
catch (Exception ex)
{
    Console.WriteLine(ex.Message); // "The array must contain at least one element."
}
```

---

## **Edge Cases Considered**
1. Normal navigation within an array works as expected.
2. Wrapping around properly loops back to the first element when at the last index.
3. An array with only one item correctly returns the same element.
4. The method throws `ArgumentNullException` if the array is null.
5. The method throws `InvalidOperationException` when the array is empty.
6. The method throws `ArgumentOutOfRangeException` if the index is negative or out of bounds.

---

## **Related Methods**
| Method | Description |
|--------|-------------|
| `GetCircularPrevious<T>` | Returns the previous element in a circular manner. |
| `RotateArray<T>` | Shifts elements in an array forward or backward in a loop. |
| `GetNextOrDefault<T>` | Returns the next element without circular navigation. |

---

## **Keywords**
Array Extension, Circular Array, Array Navigation, Looping Array, Array Wrapping, Round-Robin Array, Array Rotation, Next Element in Array, Circular Indexing, Cyclic Array, Array Traversal.

---

## **Best Practices**
- Use this method for rotating elements in a UI list or circular navigation in menus.
- Avoid calling this method on an empty array, as it will throw an exception.
- Validate `currentIndex` before using this method, especially in user-controlled scenarios.

---

### **Feedback and Contributions**
For improvements, bug fixes, or additional feature requests, please submit an issue in the QuVian SharedLibrary GitHub repository or contact the development team.

---

### **Final Thoughts**
The `GetCircularNext<T>` extension method provides an efficient way to navigate through an array in a circular manner. Its built-in safeguards ensure reliable operation, making it ideal for scenarios like menu systems, animations, and game loops.

Would you like additional functionality, such as custom step sizes or reverse navigation?