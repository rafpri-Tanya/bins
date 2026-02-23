namespace BinStoreScanner.Core;

public enum ScanStatus { Pending, Processing, Completed, Failed }

public class AppUser { public string Id { get; set; } = Guid.NewGuid().ToString(); public string Email { get; set; } = ""; }
public class Store { public int Id { get; set; } public string Name { get; set; } = ""; public bool Enabled { get; set; } = true; }
public class Scan { public Guid Id { get; set; } = Guid.NewGuid(); public int? StoreId { get; set; } public string WorkerUserId { get; set; } = ""; public DateTime CreatedAt { get; set; } = DateTime.UtcNow; public ScanStatus Status { get; set; } = ScanStatus.Pending; public int? ProcessingMs { get; set; } public string? BarcodeValue { get; set; } public string? OcrText { get; set; } public double? ConfidenceTop { get; set; } public List<ScanImage> Images { get; set; } = []; public List<Candidate> Candidates { get; set; } = []; }
public class ScanImage { public Guid Id { get; set; } = Guid.NewGuid(); public Guid ScanId { get; set; } public string FilePath { get; set; } = ""; public string Kind { get; set; } = ""; public DateTime CreatedAt { get; set; } = DateTime.UtcNow; }
public class Candidate { public Guid Id { get; set; } = Guid.NewGuid(); public Guid ScanId { get; set; } public int Rank { get; set; } public string Title { get; set; } = ""; public string? Brand { get; set; } public string? Model { get; set; } public double Confidence { get; set; } public string ReasonCodesJson { get; set; } = "[]"; public List<SellerListing> Listings { get; set; } = []; }
public class SellerListing { public Guid Id { get; set; } = Guid.NewGuid(); public Guid CandidateId { get; set; } public string Seller { get; set; } = ""; public decimal Price { get; set; } public string Currency { get; set; } = "USD"; public string Url { get; set; } = ""; public string? Condition { get; set; } public decimal? Shipping { get; set; } public DateTime LastCheckedAt { get; set; } = DateTime.UtcNow; public string RawJson { get; set; } = "{}"; }
public class SelectedMatch { public Guid Id { get; set; } = Guid.NewGuid(); public Guid ScanId { get; set; } public Guid? CandidateId { get; set; } public DateTime SelectedAt { get; set; } = DateTime.UtcNow; public string SelectedByUserId { get; set; } = ""; public bool NotFound { get; set; } }
public class AuditEvent { public Guid Id { get; set; } = Guid.NewGuid(); public string EntityType { get; set; } = ""; public string EntityId { get; set; } = ""; public string EventType { get; set; } = ""; public string? UserId { get; set; } public DateTime CreatedAt { get; set; } = DateTime.UtcNow; public string DetailsJson { get; set; } = "{}"; }

public record ConnectorItem(string Title, string Url, decimal Price, string Currency, string? Brand, string? Model, string? ImageUrl, string RawJson, string Seller);
public record ScanFeatures(string? Barcode, string OcrText, float[]? Embedding);
public interface ISellerConnector { string Name { get; } bool Enabled { get; } Task<List<ConnectorItem>> SearchAsync(string query, string? barcode, CancellationToken ct); }
public interface IBarcodeService { Task<string?> DecodeAsync(string imagePath, CancellationToken ct); }
public interface IOcrService { Task<string> ExtractAsync(string imagePath, CancellationToken ct); }
public interface IEmbeddingService { Task<float[]> EmbedAsync(string imagePath, CancellationToken ct); }
public interface IScanPipeline { Task ProcessScanAsync(Guid scanId, CancellationToken ct); }
