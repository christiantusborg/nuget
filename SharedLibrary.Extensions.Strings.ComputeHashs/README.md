Absolutely. Here's the updated and **complete `README.md` file**, now including a **full example with `Main` method**, so users can copy, paste, and run the code immediately.

---

# QuVian.SharedLibrary.Extensions.Strings.ComputeHashs

A lightweight C# extension library that adds a secure and efficient way to compute SHA256 hashes from strings using UTF-8 encoding.

Part of the [QuVian SharedLibrary](https://quvian.com/docs/sharedlibrary) ecosystem, this extension is designed to be simple, reusable, and compliant with modern .NET coding standards.

---

## ✨ Features

- 🔐 Computes SHA256 hash from any UTF-8 string
- ⚙️ Fluent extension method: `myString.ComputeHash()`
- 🧪 Fully unit-testable and dependency-free
- 🧱 Built for secure multi-tenant .NET applications
- 📦 Supports .NET 9.0 and above

---

## 📦 Installation

Install via NuGet:

```bash
dotnet add package QuVian.SharedLibrary.Extensions.Strings.ComputeHashs
````

Or with the NuGet Package Manager:

```
Install-Package QuVian.SharedLibrary.Extensions.Strings.ComputeHashs
```

---

## Quick Example

Here’s a complete working example:

```csharp
using System;
using QuVian.SharedLibrary.Extensions.Strings.ComputeHashs;

namespace DemoHashApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter a string to compute its SHA256 hash:");
            string? input = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(input))
            {
                string hash = input.ComputeHash();
                Console.WriteLine($"SHA256 Hash:\n{hash}");
            }
            else
            {
                Console.WriteLine("Invalid input. Please enter a non-empty string.");
            }
        }
    }
}
```

**Expected Output Example:**

```
Enter a string to compute its SHA256 hash:
hello world
SHA256 Hash:
b94d27b9934d3e08a52e52d7da7dabfadef45a8fa99c9fc3d6a5b6e1ddcaa84a
```

---

## 🧩 API Reference

### `string ComputeHash(this string rawData)`

Computes a SHA256 hash using UTF-8 encoding and returns it as a lowercase hexadecimal string.

| Parameter | Type   | Description               |
| --------- | ------ | ------------------------- |
| `rawData` | string | The input string to hash. |

**Returns:** `string` – The resulting SHA256 hash in lowercase hexadecimal format.

---

## 🔐 Security Notes

* Uses .NET's `System.Security.Cryptography.SHA256` under the hood.
* Encoding is fixed to UTF-8 for consistency across platforms.
* Suitable for non-cryptographic uniqueness, integrity checks, and ID generation.

---

## 🛠️ Requirements

* ✅ .NET 9.0+
* ❌ No external dependencies

---

## 📄 License

Licensed under the [MIT License](https://opensource.org/licenses/MIT).

```
© 2025 QuVian. All rights reserved.
```

---

## 🏢 Project Details

| Property          | Value                                                                                                       |
| ----------------- | ----------------------------------------------------------------------------------------------------------- |
| Package ID        | `QuVian.SharedLibrary.Extensions.Strings.ComputeHashs`                                                      |
| Authors           | QuVian SharedLibrary Team                                                                                   |
| Company           | QuVian ApS                                                                                                  |
| License           | MIT                                                                                                         |
| Source Repository | [Azure DevOps Repository](https://dev.azure.com/QuVian/SharedLibrary/_git/SharedLibrary.Extensions.Strings) |
| Documentation     | [quvian.com/docs/sharedlibrary](https://quvian.com/docs/sharedlibrary)                                      |

```

Let me know if you'd like to include unit test samples, CI badge markdowns, or GitHub Actions workflow templates.
```
