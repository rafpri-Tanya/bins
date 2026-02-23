using BinStoreScanner.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BinStoreScanner.Api.Controllers;

[ApiController]
[Route("api/analytics")]
public class AnalyticsController(AppDbContext db) : ControllerBase
{
    [HttpGet("overview")]
    public async Task<IActionResult> Overview()
    {
        var total = await db.Scans.CountAsync(); var done = await db.Scans.CountAsync(x => x.Status == BinStoreScanner.Core.ScanStatus.Completed); var conf = await db.Candidates.Select(x => x.Confidence).ToListAsync();
        return Ok(new { totalScans = total, successRate = total == 0 ? 0 : (double)done / total, avgConfidence = conf.Count == 0 ? 0 : conf.Average() });
    }
    [HttpGet("prices")]
    public async Task<IActionResult> Prices() { var prices = await db.SellerListings.Select(x => x.Price).ToListAsync(); if (!prices.Any()) return Ok(new { min = 0, median = 0, max = 0 }); var s = prices.OrderBy(x => x).ToList(); return Ok(new { min = s.First(), median = s[s.Count / 2], max = s.Last() }); }
    [HttpGet("operations")]
    public async Task<IActionResult> Operations() => Ok(new { scansPerDay = await db.Scans.GroupBy(x => x.CreatedAt.Date).Select(g => new { day = g.Key, count = g.Count() }).ToListAsync() });
}
