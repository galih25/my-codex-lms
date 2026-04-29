using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyCodexLms.Data;
using MyCodexLms.Models;

namespace MyCodexLms.Controllers;

public class InspectionsController(LmsDbContext db, IWebHostEnvironment env) : Controller
{
    public async Task<IActionResult> Create()
    {
        ViewBag.Shops = await db.Shops.ToListAsync();
        ViewBag.Items = await db.InspectionItemTemplates.ToListAsync();
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(VehicleInspection inspection, List<int> templateIds, List<ItemSeverity> severities, List<string> notes, List<IFormFile> videos)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Shops = await db.Shops.ToListAsync();
            ViewBag.Items = await db.InspectionItemTemplates.ToListAsync();
            return View(inspection);
        }

        db.VehicleInspections.Add(inspection);
        await db.SaveChangesAsync();

        var uploadsDir = Path.Combine(env.WebRootPath, "uploads");
        Directory.CreateDirectory(uploadsDir);

        for (var i = 0; i < templateIds.Count; i++)
        {
            string videoPath = string.Empty;
            if (i < videos.Count && videos[i] is { Length: > 0 })
            {
                var file = videos[i];
                var filename = $"inspection-{inspection.Id}-{templateIds[i]}-{Guid.NewGuid():N}{Path.GetExtension(file.FileName)}";
                var full = Path.Combine(uploadsDir, filename);
                await using var stream = System.IO.File.Create(full);
                await file.CopyToAsync(stream);
                videoPath = $"/uploads/{filename}";
            }

            db.InspectionItemResults.Add(new InspectionItemResult
            {
                VehicleInspectionId = inspection.Id,
                InspectionItemTemplateId = templateIds[i],
                Severity = severities[i],
                Notes = notes[i],
                VideoPath = videoPath,
                VideoDurationSeconds = 20
            });
        }

        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Details), new { id = inspection.Id });
    }

    public async Task<IActionResult> Details(int id)
    {
        var inspection = await db.VehicleInspections
            .Include(x => x.Shop)
            .Include(x => x.ItemResults).ThenInclude(x => x.InspectionItemTemplate)
            .Include(x => x.ShareLinks)
            .FirstOrDefaultAsync(x => x.Id == id);
        if (inspection is null) return NotFound();
        return View(inspection);
    }

    [HttpPost]
    public async Task<IActionResult> Share(int id)
    {
        var inspection = await db.VehicleInspections.Include(x => x.ShareLinks).FirstOrDefaultAsync(x => x.Id == id);
        if (inspection is null) return NotFound();

        var token = Guid.NewGuid().ToString("N");
        var link = new InspectionShareLink { VehicleInspectionId = id, Token = token, ExpiresAtUtc = DateTime.UtcNow.AddDays(7) };
        inspection.Status = InspectionStatus.Shared;
        inspection.SharedAtUtc = DateTime.UtcNow;
        db.InspectionShareLinks.Add(link);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Details), new { id });
    }

    [Route("inspection/share/{token}")]
    public async Task<IActionResult> PublicView(string token, string lang = "en")
    {
        var link = await db.InspectionShareLinks
            .Include(x => x.VehicleInspection)!.ThenInclude(x => x!.ItemResults).ThenInclude(x => x.InspectionItemTemplate)
            .FirstOrDefaultAsync(x => x.Token == token);
        if (link is null || link.ExpiresAtUtc < DateTime.UtcNow) return NotFound("Expired or invalid link");

        link.TotalViews += 1;
        link.FirstViewedAtUtc ??= DateTime.UtcNow;
        await db.SaveChangesAsync();
        ViewBag.Lang = lang;
        return View(link);
    }
}
