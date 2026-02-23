using BinStoreScanner.Core;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BinStoreScanner.Infrastructure;

public class ApplicationUser : IdentityUser { }

public class AppDbContext : IdentityDbContext<ApplicationUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    public DbSet<Store> Stores => Set<Store>();
    public DbSet<Scan> Scans => Set<Scan>();
    public DbSet<ScanImage> ScanImages => Set<ScanImage>();
    public DbSet<Candidate> Candidates => Set<Candidate>();
    public DbSet<SellerListing> SellerListings => Set<SellerListing>();
    public DbSet<SelectedMatch> SelectedMatches => Set<SelectedMatch>();
    public DbSet<AuditEvent> AuditEvents => Set<AuditEvent>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        base.OnModelCreating(b);
        b.Entity<Scan>().HasIndex(x => new { x.CreatedAt, x.StoreId });
        b.Entity<Candidate>().HasIndex(x => new { x.ScanId, x.Rank });
        b.Entity<SellerListing>().HasIndex(x => new { x.Seller, x.LastCheckedAt });
        b.Entity<SellerListing>().Property(x => x.Price).HasPrecision(12, 2);
        b.Entity<SellerListing>().Property(x => x.Shipping).HasPrecision(12, 2);
    }
}
