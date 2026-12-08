using Microsoft.EntityFrameworkCore;

namespace DataTables.ServerSide.Example.Data;

public static class SeedData
{
    public static async Task InitializeAsync(AppDbContext db)
    {
        await db.Database.EnsureCreatedAsync();

        if (await db.Members.AnyAsync())
        {
            return;
        }

        db.Members.AddRange(
            new Member { Id = 1, Name = "James Anderson", Email = "james.anderson@example.com", MembershipType = "Senior", Status = "Active", JoinedDate = new DateOnly(2022, 4, 12) },
            new Member { Id = 2, Name = "Sarah Mitchell", Email = "sarah.mitchell@example.com", MembershipType = "Junior", Status = "Active", JoinedDate = new DateOnly(2023, 6, 18) },
            new Member { Id = 3, Name = "David Williams", Email = "david.williams@example.com", MembershipType = "Senior", Status = "Pending", JoinedDate = new DateOnly(2026, 3, 1) },
            new Member { Id = 4, Name = "Emily Thompson", Email = "emily.thompson@example.com", MembershipType = "Social", Status = "Active", JoinedDate = new DateOnly(2024, 2, 15) },
            new Member { Id = 5, Name = "Oliver Brown", Email = "oliver.brown@example.com", MembershipType = "Junior", Status = "Active", JoinedDate = new DateOnly(2023, 9, 10) },
            new Member { Id = 6, Name = "Charlotte Davis", Email = "charlotte.davis@example.com", MembershipType = "Senior", Status = "Expired", JoinedDate = new DateOnly(2021, 5, 22) },
            new Member { Id = 7, Name = "William Wilson", Email = "william.wilson@example.com", MembershipType = "Senior", Status = "Active", JoinedDate = new DateOnly(2020, 4, 1) },
            new Member { Id = 8, Name = "Amelia Taylor", Email = "amelia.taylor@example.com", MembershipType = "Junior", Status = "Active", JoinedDate = new DateOnly(2025, 1, 12) },
            new Member { Id = 9, Name = "George Evans", Email = "george.evans@example.com", MembershipType = "Social", Status = "Suspended", JoinedDate = new DateOnly(2022, 8, 20) },
            new Member { Id = 10, Name = "Isla Thomas", Email = "isla.thomas@example.com", MembershipType = "Senior", Status = "Active", JoinedDate = new DateOnly(2023, 4, 11) },
            new Member { Id = 11, Name = "Harry Roberts", Email = "harry.roberts@example.com", MembershipType = "Junior", Status = "Pending", JoinedDate = new DateOnly(2026, 2, 14) },
            new Member { Id = 12, Name = "Mia Johnson", Email = "mia.johnson@example.com", MembershipType = "Senior", Status = "Active", JoinedDate = new DateOnly(2021, 7, 19) },
            new Member { Id = 13, Name = "Jack Walker", Email = "jack.walker@example.com", MembershipType = "Senior", Status = "Active", JoinedDate = new DateOnly(2019, 3, 21) },
            new Member { Id = 14, Name = "Grace Wright", Email = "grace.wright@example.com", MembershipType = "Social", Status = "Expired", JoinedDate = new DateOnly(2020, 6, 30) },
            new Member { Id = 15, Name = "Thomas Green", Email = "thomas.green@example.com", MembershipType = "Senior", Status = "Active", JoinedDate = new DateOnly(2024, 8, 1) },
            new Member { Id = 16, Name = "Freya Hall", Email = "freya.hall@example.com", MembershipType = "Junior", Status = "Active", JoinedDate = new DateOnly(2025, 4, 3) },
            new Member { Id = 17, Name = "Noah Clarke", Email = "noah.clarke@example.com", MembershipType = "Senior", Status = "Active", JoinedDate = new DateOnly(2022, 9, 15) },
            new Member { Id = 18, Name = "Poppy Lewis", Email = "poppy.lewis@example.com", MembershipType = "Social", Status = "Pending", JoinedDate = new DateOnly(2026, 1, 8) },
            new Member { Id = 19, Name = "Charlie Robinson", Email = "charlie.robinson@example.com", MembershipType = "Senior", Status = "Active", JoinedDate = new DateOnly(2023, 5, 10) },
            new Member { Id = 20, Name = "Evie Wood", Email = "evie.wood@example.com", MembershipType = "Junior", Status = "Active", JoinedDate = new DateOnly(2024, 3, 17) }
        );

        await db.SaveChangesAsync();
    }
}
