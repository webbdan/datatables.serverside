using DataTables.ServerSide.Models;
using DataTables.ServerSide.Processing;

namespace DataTables.ServerSide.Extensions;

public static class DataTablesQueryableExtensions
{
    public static Task<DataTablesResponse<T>> ToDataTablesResponseAsync<T>(
        this IQueryable<T> query,
        DataTablesRequest request,
        CancellationToken cancellationToken = default)
    {
        return DataTablesProcessor.ProcessAsync(query, request, cancellationToken);
    }
}
