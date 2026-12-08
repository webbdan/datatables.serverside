namespace DataTables.ServerSide.Example.Data;

public sealed class Member
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string MembershipType { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;

    public DateOnly JoinedDate { get; set; }
}
