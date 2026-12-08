namespace DataTables.ServerSide.Models;

public sealed class DataTablesColumn
{
    public string? Data { get; set; }

    public string? Name { get; set; }

    public bool Searchable { get; set; } = true;

    public bool Orderable { get; set; } = true;

    public DataTablesSearch Search { get; set; } = new();
}
