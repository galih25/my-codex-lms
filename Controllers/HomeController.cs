using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyCodexLms.Data;

namespace MyCodexLms.Controllers;

public class HomeController(LmsDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        var inspections = await db.VehicleInspections
            .Include(x => x.ShareLinks)
            .OrderByDescending(x => x.CreatedAtUtc)
            .Take(10)
            .ToListAsync();

        ViewBag.Total = await db.VehicleInspections.CountAsync();
        ViewBag.Shared = await db.VehicleInspections.CountAsync(x => x.Status == Models.InspectionStatus.Shared);
        ViewBag.WatchRate = inspections.Any() ? inspections.Count(x => x.ShareLinks.Any(s => s.TotalViews > 0)) * 100 / inspections.Count : 0;
        return View(inspections);
    }
}
