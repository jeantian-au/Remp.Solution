using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Remp.Models.Entities;


namespace Remp.DataAccess.Data;

public class RempDbContext : IdentityDbContext<User>
{
    public RempDbContext(DbContextOptions<RempDbContext> options) : base(options) { }
    public DbSet<Agent> Agents { get; set; }
    public DbSet<CaseContact> CaseContacts { get; set; }
    public DbSet<AgentListingCase> AgentListingCases { get; set; }
    public DbSet<AgentPhotographyCompany> AgentPhotographyCompanies { get; set; }
    public DbSet<ListingCase> ListingCases { get; set; }
    public DbSet<MediaAsset> MediaAssets { get; set; }
    public DbSet<PhotographyCompany> PhotographyCompanies { get; set; }
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.Entity<AgentListingCase>()
            .HasKey(alc => new { alc.AgentId, alc.ListingCaseId });

        builder.Entity<AgentPhotographyCompany>()
            .HasKey(apc => new { apc.AgentId, apc.PhotographyCompanyId });

        builder.Entity<Agent>()
            .HasOne(a => a.User)
            .WithOne(u => u.Agent)
            .HasForeignKey<Agent>(a => a.Id)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<PhotographyCompany>()
            .HasOne(p => p.User)
            .WithOne(u => u.PhotographyCompany)
            .HasForeignKey<PhotographyCompany>(p => p.Id)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<ListingCase>()
            .Property(lc => lc.Latitude)
            .HasPrecision(9, 6);

        builder.Entity<ListingCase>()
            .Property(lc => lc.Longitude)
            .HasPrecision(9, 6);

        builder.Entity<ListingCase>()
            .HasOne(lc => lc.User)
            .WithMany(u => u.ListingCases)
            .HasForeignKey(lc => lc.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<MediaAsset>()
            .HasOne(ma => ma.User)
            .WithMany(u => u.MediaAssets)
            .HasForeignKey(ma => ma.UserId)
            .OnDelete(DeleteBehavior.Restrict);

    }
}