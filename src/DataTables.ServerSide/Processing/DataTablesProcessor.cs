using System.Linq.Expressions;
using System.Reflection;
using DataTables.ServerSide.Models;
using Microsoft.EntityFrameworkCore;

namespace DataTables.ServerSide.Processing;

internal static class DataTablesProcessor
{
    public static async Task<DataTablesResponse<T>> ProcessAsync<T>(
        IQueryable<T> source,
        DataTablesRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(request);

        var recordsTotal = await source.CountAsync(cancellationToken);

        var filtered = ApplySearch(source, request);
        var recordsFiltered = await filtered.CountAsync(cancellationToken);

        var ordered = ApplySort(filtered, request);
        var paged = ApplyPaging(ordered, request);

        var data = await paged.ToListAsync(cancellationToken);

        return new DataTablesResponse<T>
        {
            Draw = request.Draw,
            RecordsTotal = recordsTotal,
            RecordsFiltered = recordsFiltered,
            Data = data
        };
    }

    private static IQueryable<T> ApplySearch<T>(IQueryable<T> source, DataTablesRequest request)
    {
        var searchValue = request.Search?.Value?.Trim();
        if (string.IsNullOrEmpty(searchValue) || request.Columns.Count == 0)
        {
            return source;
        }

        var parameter = Expression.Parameter(typeof(T), "x");
        var pattern = Expression.Constant($"%{EscapeLikePattern(searchValue)}%");
        Expression? combined = null;

        // EF.Functions.Like(property, pattern)
        var likeMethod = typeof(DbFunctionsExtensions).GetMethod(
            nameof(DbFunctionsExtensions.Like),
            [typeof(DbFunctions), typeof(string), typeof(string)])!;

        var efFunctions = Expression.Property(null, typeof(EF), nameof(EF.Functions));

        foreach (var column in request.Columns)
        {
            if (!column.Searchable)
            {
                continue;
            }

            var property = PropertyAccessor.ResolveColumnProperty(typeof(T), column.Data, column.Name);
            if (property is null || property.PropertyType != typeof(string))
            {
                continue;
            }

            var access = PropertyAccessor.BuildPropertyAccess(parameter, property);
            var likeCall = Expression.Call(likeMethod, efFunctions, access, pattern);

            combined = combined is null
                ? likeCall
                : Expression.OrElse(combined, likeCall);
        }

        if (combined is null)
        {
            return source;
        }

        var lambda = Expression.Lambda<Func<T, bool>>(combined, parameter);
        return source.Where(lambda);
    }

    private static string EscapeLikePattern(string value)
    {
        return value
            .Replace("[", "[[]", StringComparison.Ordinal)
            .Replace("%", "[%]", StringComparison.Ordinal)
            .Replace("_", "[_]", StringComparison.Ordinal);
    }

    private static IQueryable<T> ApplySort<T>(IQueryable<T> source, DataTablesRequest request)
    {
        if (request.Order.Count == 0 || request.Columns.Count == 0)
        {
            return source;
        }

        IOrderedQueryable<T>? ordered = null;

        foreach (var order in request.Order)
        {
            if (order.Column < 0 || order.Column >= request.Columns.Count)
            {
                continue;
            }

            var column = request.Columns[order.Column];
            if (!column.Orderable)
            {
                continue;
            }

            var property = PropertyAccessor.ResolveColumnProperty(typeof(T), column.Data, column.Name);
            if (property is null)
            {
                continue;
            }

            var descending = string.Equals(order.Dir, "desc", StringComparison.OrdinalIgnoreCase);
            ordered = ordered is null
                ? ApplyOrder(source, property, descending, thenBy: false)
                : ApplyOrder(ordered, property, descending, thenBy: true);
        }

        return ordered ?? source;
    }

    private static IOrderedQueryable<T> ApplyOrder<T>(
        IQueryable<T> source,
        PropertyInfo property,
        bool descending,
        bool thenBy)
    {
        var parameter = Expression.Parameter(typeof(T), "x");
        var access = PropertyAccessor.BuildPropertyAccess(parameter, property);
        var keySelector = Expression.Lambda(access, parameter);

        var methodName = thenBy
            ? (descending ? "ThenByDescending" : "ThenBy")
            : (descending ? "OrderByDescending" : "OrderBy");

        var result = typeof(Queryable).GetMethods()
            .Where(m => m.Name == methodName && m.GetParameters().Length == 2)
            .Single()
            .MakeGenericMethod(typeof(T), property.PropertyType)
            .Invoke(null, [source, keySelector]);

        return (IOrderedQueryable<T>)result!;
    }

    private static IQueryable<T> ApplyPaging<T>(IQueryable<T> source, DataTablesRequest request)
    {
        var start = Math.Max(0, request.Start);
        var query = source.Skip(start);

        // DataTables uses length == -1 to mean "all rows".
        if (request.Length < 0)
        {
            return query;
        }

        return query.Take(request.Length);
    }
}
