using System.Collections.Concurrent;
using System.Linq.Expressions;
using System.Reflection;

namespace DataTables.ServerSide.Processing;

internal static class PropertyAccessor
{
    private static readonly ConcurrentDictionary<Type, IReadOnlyDictionary<string, PropertyInfo>> PropertyCache = new();

    public static PropertyInfo? FindProperty(Type type, string? name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return null;
        }

        var properties = PropertyCache.GetOrAdd(type, static t =>
            t.GetProperties(BindingFlags.Instance | BindingFlags.Public)
                .Where(p => p.CanRead && p.GetIndexParameters().Length == 0)
                .GroupBy(p => p.Name, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase));

        return properties.TryGetValue(name, out var property) ? property : null;
    }

    public static PropertyInfo? ResolveColumnProperty(Type type, string? data, string? name)
    {
        return FindProperty(type, data) ?? FindProperty(type, name);
    }

    public static Expression BuildPropertyAccess(ParameterExpression parameter, PropertyInfo property)
    {
        return Expression.Property(parameter, property);
    }
}
