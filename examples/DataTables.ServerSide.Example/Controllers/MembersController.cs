using DataTables.ServerSide.Example.Data;
using DataTables.ServerSide.Extensions;
using DataTables.ServerSide.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DataTables.ServerSide.Example.Controllers;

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
