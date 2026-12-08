# DataTables.ServerSide

EF Core helpers for [DataTables](https://datatables.net/) **server-side** processing: paging, global search, and sorting against an `IQueryable<T>`.

## Install

```bash
dotnet add package DataTables.ServerSide
```

## Quick start

### 1. Accept the DataTables request

DataTables posts form fields (`draw`, `start`, `length`, `search[value]`, `order[...]`, `columns[...]`). Bind them with `[FromForm]`:

```csharp
using DataTables.ServerSide.Extensions;
using DataTables.ServerSide.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/members")]
public sealed class MembersController(AppDbContext db) : ControllerBase
{
    [HttpPost]
    public Task<DataTablesResponse<Member>> GetMembers(
        [FromForm] DataTablesRequest request,
        CancellationToken cancellationToken)
    {
        return db.Members
            .AsNoTracking()
            .ToDataTablesResponseAsync(request, cancellationToken);
    }
}
```

### 2. Point DataTables at the endpoint

```js
new DataTable('#membersTable', {
  processing: true,
  serverSide: true,
  ajax: {
    url: '/api/members',
    type: 'POST'
  },
  columns: [
    { data: 'name', name: 'Name' },
    { data: 'email', name: 'Email' },
    { data: 'status', name: 'Status' }
  ]
});
```

`columns[].data` / `columns[].name` must map to public properties on your entity (case-insensitive). Unknown names are ignored.

## What the library does

`ToDataTablesResponseAsync` runs this pipeline on your query:

1. **`recordsTotal`** — count before search  
2. **Search** — global `search.value` as `EF.Functions.Like` across searchable **string** columns  
3. **`recordsFiltered`** — count after search  
4. **Sort** — `order[]` mapped to entity properties  
5. **Page** — `Skip(start).Take(length)` (`length == -1` returns all rows)

Response shape matches what DataTables expects (`draw`, `recordsTotal`, `recordsFiltered`, `data`). Echoing `draw` avoids race conditions when requests overlap.

## Tips

- Pre-filter the `IQueryable` before calling the extension (tenant, soft-delete, etc.).
- Prefer `AsNoTracking()` for read-only grids.
- Only string properties participate in global search; non-string columns can still be sorted.
- Keep column `data`/`name` values aligned with your C# property names (camelCase `data` is fine).

## Example project

See `examples/DataTables.ServerSide.Example` in the repository for a full ASP.NET Core + SQLite demo, including export formatting patterns for Excel/PDF.
