using BinStoreScanner.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BinStoreScanner.Web.Controllers;

public class AnalyticsController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        ViewBag.Total = await db.Scans.CountAsync();
        ViewBag.Success = await db.Scans.CountAsync(x => x.Status == BinStoreScanner.Core.ScanStatus.Completed);
        ViewBag.TopBrands = await db.Candidates.Where(x => x.Brand != null).GroupBy(x => x.Brand!).Select(g => new { Brand = g.Key, Count = g.Count() }).OrderByDescending(x => x.Count).Take(10).ToListAsync();
        return View();
    }
}
