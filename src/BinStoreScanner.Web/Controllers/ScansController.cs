using BinStoreScanner.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BinStoreScanner.Web.Controllers;

public class ScansController(AppDbContext db) : Controller
{
    [HttpGet] public IActionResult New() => View();
    [HttpPost]
    public async Task<IActionResult> New(List<IFormFile> files)
    {
        using var client = new HttpClient();
        using var form = new MultipartFormDataContent();
        foreach (var f in files) form.Add(new StreamContent(f.OpenReadStream()), "files", f.FileName);
        var res = await client.PostAsync("http://localhost:5242/api/scans", form);
        var txt = await res.Content.ReadAsStringAsync();
        ViewBag.Result = txt;
        return View();
    }
    [HttpGet]
    public async Task<IActionResult> Details(Guid id)
    {
        var scan = await db.Scans.Include(x => x.Candidates).ThenInclude(x => x.Listings).FirstOrDefaultAsync(x => x.Id == id);
        return View(scan);
    }
}
