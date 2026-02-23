using BinStoreScanner.Core;
using BinStoreScanner.Infrastructure;
using Hangfire;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BinStoreScanner.Api.Controllers;

[ApiController]
[Route("api/scans")]
public class ScansController(AppDbContext db, IBackgroundJobClient jobs, IWebHostEnvironment env) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create([FromForm] List<IFormFile> files)
    {
        if (files.Count is < 2 or > 6) return BadRequest("Upload 2-6 images");
        var scan = new Scan { WorkerUserId = "demo-worker" }; db.Scans.Add(scan);
        var dir = Path.Combine(env.ContentRootPath, "uploads", scan.Id.ToString()); Directory.CreateDirectory(dir);
        foreach (var f in files) { var p = Path.Combine(dir, f.FileName); await using var s = System.IO.File.Create(p); await f.CopyToAsync(s); db.ScanImages.Add(new ScanImage { ScanId = scan.Id, FilePath = p, Kind = "unknown" }); }
        await db.SaveChangesAsync(); jobs.Enqueue<ScanJobs>(x => x.RunScan(scan.Id));
        return Ok(new { scan.Id, scan.Status });
    }
    [HttpGet("{id:guid}")] public async Task<IActionResult> Get(Guid id) => (await db.Scans.Include(x => x.Candidates).ThenInclude(x => x.Listings).FirstOrDefaultAsync(x => x.Id == id)) is { } s ? Ok(s) : NotFound();
    [HttpPost("{id:guid}/select-candidate")] public async Task<IActionResult> Select(Guid id, [FromBody] SelectRequest req) { db.SelectedMatches.Add(new SelectedMatch { ScanId = id, CandidateId = req.CandidateId, NotFound = req.NotFound, SelectedByUserId = "demo-worker" }); await db.SaveChangesAsync(); return Ok(); }
    public record SelectRequest(Guid? CandidateId, bool NotFound);
}
