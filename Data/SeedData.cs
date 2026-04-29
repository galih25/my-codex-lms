using Microsoft.EntityFrameworkCore;
using MyCodexLms.Models;

namespace MyCodexLms.Data;

public static class SeedData
{
    public static async Task InitializeAsync(IServiceProvider serviceProvider)
    {
        await using var context = serviceProvider.GetRequiredService<LmsDbContext>();
        await context.Database.EnsureCreatedAsync();

        if (!await context.InspectionItemTemplates.AnyAsync())
        {
            var templates = new[]
            {
                new InspectionItemTemplate { NameEn = "Engine Bay", NameId = "Ruang Mesin" },
                new InspectionItemTemplate { NameEn = "Brake System", NameId = "Sistem Rem" },
                new InspectionItemTemplate { NameEn = "Tire Condition", NameId = "Kondisi Ban" },
                new InspectionItemTemplate { NameEn = "Underbody Leak", NameId = "Kebocoran Kolong" },
                new InspectionItemTemplate { NameEn = "Lights & Signals", NameId = "Lampu & Sinyal" }
            };
            await context.InspectionItemTemplates.AddRangeAsync(templates);
        }

        if (!await context.Shops.AnyAsync())
        {
            await context.Shops.AddRangeAsync(
                new Shop { Name = "Jakarta Prime Auto", Code = "JKT-01" },
                new Shop { Name = "Bandung Prime Auto", Code = "BDG-01" }
            );
        }

        await context.SaveChangesAsync();
    }
}
