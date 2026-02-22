using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;
using System.Reflection;
using System.Text.Json;
using QuVian.SharedLibrary.Filters.Essentials;

namespace QuVian.SharedLibrary.Repositories.Specifications;

[SuppressMessage("Style", "IDE1006:Naming Styles")]
public static class WhereBuilderExtension
{
    private static readonly MethodInfo ContainsMethod =
        typeof(string).GetMethod(nameof(string.Contains), new[] { typeof(string) })!
        ?? throw new MissingMethodException("string.Contains(string)");

    private static readonly MethodInfo StartsWithMethod =
        typeof(string).GetMethod(nameof(string.StartsWith), new[] { typeof(string) })!
        ?? throw new MissingMethodException("string.StartsWith(string)");

    private static readonly MethodInfo EndsWithMethod =
        typeof(string).GetMethod(nameof(string.EndsWith), new[] { typeof(string) })!
        ?? throw new MissingMethodException("string.EndsWith(string)");

    public static Expression<Func<T, bool>>? GetExpression<T>(IList<Filter> filters,
                                                              Expression? seed = null)
    {
        Debug.Assert(filters is not null);

        if (filters.Count == 0 && seed is null) return null;

        var param  = Expression.Parameter(typeof(T), "t");
        var queue  = new Queue<Filter>(filters);
        Expression? body = seed;

        while (queue.TryDequeue(out var first))
        {
            var second = queue.Count > 0 ? queue.Dequeue() : null;

            var chunk = second is null
                        ? BuildSingle(param, first)
                        : Expression.AndAlso(BuildSingle(param, first),
                                             BuildSingle(param, second));

            body = body is null ? chunk : Expression.AndAlso(body, chunk);
        }

        return Expression.Lambda<Func<T, bool>>(body!, param);
    }

    // ---------- helpers -----------------------------------------------------

    private static Expression BuildSingle(ParameterExpression param, Filter filter)
    {
        var member = Expression.Property(param, filter.PropertyName);

        // Convert the incoming value so its *runtime* type matches member.Type
        object value = filter.Value switch
        {
            JsonElement je => ConvertJsonElement(je, member.Type),
            _            => Convert.ChangeType(filter.Value, member.Type)!
        };

        var constant = Expression.Constant(value, member.Type);

        return filter.Operation switch
        {
            Operation.Equals             => Expression.Equal(member, constant),
            Operation.NotEqual           => Expression.NotEqual(member, constant),
            Operation.GreaterThan        => Expression.GreaterThan(member, constant),
            Operation.GreaterThanOrEqual => Expression.GreaterThanOrEqual(member, constant),
            Operation.LessThan           => Expression.LessThan(member, constant),
            Operation.LessThanOrEqual    => Expression.LessThanOrEqual(member, constant),
            Operation.Contains           => CallStringMethod(member, constant, ContainsMethod, filter.Operation),
            Operation.StartsWith         => CallStringMethod(member, constant, StartsWithMethod, filter.Operation),
            Operation.EndsWith           => CallStringMethod(member, constant, EndsWithMethod,  filter.Operation),
            _ => throw new NotSupportedException($"Unsupported operation {filter.Operation}")
        };
    }

    private static Expression CallStringMethod(MemberExpression member,
                                               ConstantExpression constant,
                                               MethodInfo method,
                                               Operation op)
    {
        if (member.Type != typeof(string))
            throw new NotSupportedException($"{op} can only be used on string properties");

        return Expression.Call(member, method, constant);
    }

    private static object ConvertJsonElement(JsonElement element, Type target)
    {
        if (target == typeof(string))  return element.GetString()!;
        if (target == typeof(int))     return element.GetInt32();
        if (target == typeof(long))    return element.GetInt64();
        if (target == typeof(bool))    return element.GetBoolean();
        if (target.IsEnum)             return Enum.Parse(target, element.GetString()!, true);

        // Fallback – let STJ do the heavy lifting
        return JsonSerializer.Deserialize(element.GetRawText(), target)!;
    }
}
