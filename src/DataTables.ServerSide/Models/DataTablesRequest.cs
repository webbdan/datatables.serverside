namespace DataTables.ServerSide.Models;

public sealed class DataTablesRequest
{
    public int Draw { get; set; }

    public int Start { get; set; }

    public int Length { get; set; } = 10;

    public DataTablesSearch Search { get; set; } = new();

    public List<DataTablesOrder> Order { get; set; } = [];

    public List<DataTablesColumn> Columns { get; set; } = [];
}
