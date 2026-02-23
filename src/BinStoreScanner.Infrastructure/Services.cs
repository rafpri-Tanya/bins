using System.Text.Json;
using BinStoreScanner.Core;
using Hangfire;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;

namespace BinStoreScanner.Infrastructure;

public class ZxingBarcodeService : IBarcodeService
{
    public Task<string?> DecodeAsync(string imagePath, CancellationToken ct) => Task.FromResult<string?>(null);
}
public class StubOcrService : IOcrService
{
    public Task<string> ExtractAsync(string imagePath, CancellationToken ct) => Task.FromResult(Path.GetFileNameWithoutExtension(imagePath).Replace('_', ' '));
}
public class StubEmbeddingService : IEmbeddingService
{
    public Task<float[]> EmbedAsync(string imagePath, CancellationToken ct) => Task.FromResult(new float[] { 0.1f, 0.2f, 0.3f, 0.4f });
}

public class MockSellerConnector : ISellerConnector
{
    public string Name => "Mock";
    public bool Enabled => true;
    public Task<List<ConnectorItem>> SearchAsync(string query, string? barcode, CancellationToken ct) =>
        Task.FromResult(new List<ConnectorItem> { new($"{query} Sample", "https://example.com/item1", 19.99m, "USD", "BrandX", "ModelY", null, "{}", Name) });
}
public class EbayConnector(IConfiguration cfg) : ISellerConnector
{
    public string Name => "eBay";
    public bool Enabled => !string.IsNullOrWhiteSpace(cfg["ApiKeys:EbayClientId"]);
    public Task<List<ConnectorItem>> SearchAsync(string query, string? barcode, CancellationToken ct) => Task.FromResult(new List<ConnectorItem>());
}
public class WalmartConnector(IConfiguration cfg) : ISellerConnector
{
    public string Name => "Walmart";
    public bool Enabled => !string.IsNullOrWhiteSpace(cfg["ApiKeys:WalmartApiKey"]);
    public Task<List<ConnectorItem>> SearchAsync(string query, string? barcode, CancellationToken ct) => Task.FromResult(new List<ConnectorItem>());
}
public class AmazonPaApiConnector(IConfiguration cfg) : ISellerConnector
{
    public string Name => "Amazon";
    public bool Enabled => !string.IsNullOrWhiteSpace(cfg["ApiKeys:AmazonAccessKey"]);
    public Task<List<ConnectorItem>> SearchAsync(string query, string? barcode, CancellationToken ct) => Task.FromResult(new List<ConnectorItem>());
}

public class ScanPipeline(AppDbContext db, IEnumerable<ISellerConnector> connectors, IBarcodeService barcode, IOcrService ocr, IEmbeddingService embedding, IMemoryCache cache) : IScanPipeline
{
    public async Task ProcessScanAsync(Guid scanId, CancellationToken ct)
    {
        var scan = await db.Scans.Include(x => x.Images).FirstAsync(x => x.Id == scanId, ct);
        var started = DateTime.UtcNow;
        scan.Status = ScanStatus.Processing; await db.SaveChangesAsync(ct);
        var texts = new List<string>(); string? bar = null;
        foreach (var img in scan.Images)
        {
            bar ??= await barcode.DecodeAsync(img.FilePath, ct);
            texts.Add(await ocr.ExtractAsync(img.FilePath, ct));
            _ = await embedding.EmbedAsync(img.FilePath, ct);
        }
        scan.BarcodeValue = bar;
        scan.OcrText = string.Join(" ", texts);
        var q = string.IsNullOrWhiteSpace(scan.OcrText) ? (bar ?? "unknown") : scan.OcrText;
        var items = new List<ConnectorItem>();
        foreach (var c in connectors.Where(x => x.Enabled))
        {
            var key = $"{c.Name}:{q}:{bar}";
            if (!cache.TryGetValue(key, out List<ConnectorItem>? outItems))
            {
                outItems = await c.SearchAsync(q, bar, ct);
                cache.Set(key, outItems, TimeSpan.FromMinutes(20));
            }
            items.AddRange(outItems!);
        }
        var ranked = items.GroupBy(x => x.Title).Select((g, i) => new Candidate
        {
            ScanId = scan.Id,
            Rank = i + 1,
            Title = g.Key,
            Brand = g.First().Brand,
            Model = g.First().Model,
            Confidence = Math.Min(1.0, (bar != null ? 0.65 : 0.2) + 0.2 + 0.1),
            ReasonCodesJson = JsonSerializer.Serialize(new[] { bar != null ? "BARCODE_MATCH" : "NO_BARCODE", "OCR_MATCH", "VISUAL_MATCH" })
        }).Take(5).ToList();
        db.Candidates.AddRange(ranked); await db.SaveChangesAsync(ct);
        foreach (var c in ranked)
            foreach (var l in items.Where(x => x.Title == c.Title))
                db.SellerListings.Add(new SellerListing { CandidateId = c.Id, Seller = l.Seller, Url = l.Url, Price = l.Price, Currency = l.Currency, Condition = "Unknown", Shipping = 0, RawJson = l.RawJson });
        scan.ConfidenceTop = ranked.FirstOrDefault()?.Confidence;
        scan.Status = ScanStatus.Completed;
        scan.ProcessingMs = (int)(DateTime.UtcNow - started).TotalMilliseconds;
        await db.SaveChangesAsync(ct);
    }
}

public class ScanJobs(IScanPipeline pipeline)
{
    [AutomaticRetry(Attempts = 1)]
    public Task RunScan(Guid scanId) => pipeline.ProcessScanAsync(scanId, CancellationToken.None);
}
