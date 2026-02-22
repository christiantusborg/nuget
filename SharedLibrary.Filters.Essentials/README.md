# 📘 QuVian.SharedLibrary.Filters.Essentials

A lightweight and extensible .NET library that provides models for filtering and sorting operations commonly used in querying collections or data sources like Entity Framework, LINQ, or custom APIs.

---

## ✨ Features

- Define filters with supported operations: equals, contains, comparison, etc.
- Support for case-insensitive string comparisons.
- Configure multi-field sorting with `SortDirection`.
- Easily integrate with dynamic query builders and repositories.

---

## 📦 Installation

If published to NuGet:

```bash
dotnet add package QuVian.SharedLibrary.Filters.Essentials
```

---

## 🧱 Classes and Enums

### `Filter`

```csharp
public class Filter
{
    public string PropertyName { get; set; } = string.Empty;
    public Operation Operation { get; set; }
    public object? Value { get; set; }
}
```

**Purpose**: Represents a single filter condition applied to a data set.

#### Example:
```csharp
var filter = new Filter
{
    PropertyName = "Age",
    Operation = Operation.GreaterThan,
    Value = 18
};
```

---

### `Operation` (enum)

```csharp
public enum Operation
{
    Equals = 0,
    GreaterThan = 1,
    LessThan = 2,
    GreaterThanOrEqual = 3,
    LessThanOrEqual = 4,
    Contains = 5,
    StartsWith = 6,
    EndsWith = 7,
    NotEqual = 8
}
```

**Purpose**: Specifies the comparison operation used in a filter.

#### Example:
```csharp
Operation op = Operation.Contains;
```

---

### `Sorting`

```csharp
public class Sorting
{
    public string SortField { get; init; } = null!;
    public SortDirection Direction { get; init; }
}
```

**Purpose**: Describes sorting configuration for a specific field.

#### Example:
```csharp
var sorting = new Sorting
{
    SortField = "LastName",
    Direction = SortDirection.Ascending
};
```

---

### `SortDirection` (enum)

```csharp
public enum SortDirection
{
    Descending,
    Ascending
}
```

**Purpose**: Defines whether the sorting should be ascending or descending.

#### Example:
```csharp
SortDirection dir = SortDirection.Descending;
```

---

## 🔍 Example: Building a Dynamic LINQ Query

Suppose you want to build a LINQ query dynamically using filters and sorting:

```csharp
var filters = new List<Filter>
{
    new() { PropertyName = "FirstName", Operation = Operation.StartsWith, Value = "A" },
    new() { PropertyName = "Age", Operation = Operation.GreaterThanOrEqual, Value = 21 }
};

var sorting = new Sorting
{
    SortField = "LastName",
    Direction = SortDirection.Ascending
};

IQueryable<User> query = dbContext.Users;

foreach (var filter in filters)
{
    query = query.ApplyFilter(filter); // Assume ApplyFilter is your custom extension method
}

query = sorting.Direction == SortDirection.Ascending
    ? query.OrderByDynamic(sorting.SortField)
    : query.OrderByDescendingDynamic(sorting.SortField); // Custom extensions
```

---

## 💡 Best Practices

- Use `System.Linq.Expressions` to build filterable expressions at runtime.
- Always sanitize or validate `PropertyName` to avoid injection when used in dynamic queries.
- Use `TryParse` or type casting for safe conversion of `Value` before applying operations.

---

## 🛠 Integration Tip

If you're using Entity Framework Core or similar ORMs, you can write extension methods like:

```csharp
public static IQueryable<T> ApplyFilter<T>(this IQueryable<T> query, Filter filter)
{
    // Build expression dynamically using System.Linq.Expressions
    // Example: where T.PropertyName == filter.Value
    // Return filtered query
}
```
