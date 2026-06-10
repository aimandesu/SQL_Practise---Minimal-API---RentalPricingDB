using Microsoft.EntityFrameworkCore;
using RentalPricing.Models;

namespace RentalPricing;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
        
    }
    
    public virtual DbSet<Property> Properties => Set<Property>();
    public virtual DbSet<FurnishingStatus> FurnishingStatus => Set<FurnishingStatus>();
    public virtual DbSet<PropertyFacility> PropertyFacilities => Set<PropertyFacility>();
    public virtual DbSet<PropertyBenefit> PropertyBenefits => Set<PropertyBenefit>();
    public virtual DbSet<Benefit> Benefits => Set<Benefit>();
    public virtual DbSet<Apartment> Apartments => Set<Apartment>();
    public virtual DbSet<PropertyType> PropertyTypes => Set<PropertyType>();
    public virtual DbSet<Facility> Facilities => Set<Facility>();
    public virtual DbSet<Location> Locations => Set<Location>();
    public virtual DbSet<Listing> Listings => Set<Listing>();
    public virtual DbSet<Region> Regions => Set<Region>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
     {
        modelBuilder.Entity<Property>(entity =>
        {
            entity.ToTable("Property", "dbo");
            entity.HasKey(e => new { e.Id });
            entity.Property(e => e.Id).HasColumnName("Id");
            entity.Property(e => e.PropertyName).HasColumnName("PropertyName");
            entity.Property(e => e.CompletionYear).HasColumnName("CompletionYear");
            entity.Property(e => e.Rooms).HasColumnName("Rooms");
            entity.Property(e => e.Bathrooms).HasColumnName("Bathrooms");
            entity.Property(e => e.ParkingSpots).HasColumnName("ParkingSpots");
            entity.Property(e => e.SizeSqft).HasColumnName("SizeSqft");
            entity.Property(e => e.LocationId).HasColumnName("LocationID");
            entity.Property(e => e.PropertyTypeId).HasColumnName("PropertyTypeId");
            entity.Property(e => e.FurnishingStatusId).HasColumnName("FurnishingStatusID");
            entity.HasOne(d => d.FurnishingStatus)
                .WithMany(p => p.Property)
                .HasForeignKey(d => d.FurnishingStatusId);
            entity.HasOne(d => d.PropertyType)
                .WithMany(p => p.Property)
                .HasForeignKey(d => d.PropertyTypeId);
            entity.HasOne(d => d.Location)
                .WithMany(p => p.Property)
                .HasForeignKey(d => d.LocationId);
        });

        modelBuilder.Entity<FurnishingStatus>(entity =>
        {
            entity.ToTable("FurnishingStatus", "dbo");
            entity.HasKey(e => new { e.Id });
            entity.Property(e => e.Id).HasColumnName("Id");
            entity.Property(e => e.Status).HasColumnName("Status");
        });

        modelBuilder.Entity<PropertyFacility>(entity =>
        {
            entity.ToTable("PropertyFacility", "dbo");
            entity.HasKey(e => new { e.Id });
            entity.Property(e => e.Id).HasColumnName("Id");
            entity.Property(e => e.FacilityId).HasColumnName("FacilityId");
            entity.HasOne(d => d.Property)
                .WithMany(p => p.PropertyFacility)
                .HasForeignKey(d => d.Id);
            entity.HasOne(d => d.Facility)
                .WithMany(p => p.PropertyFacility)
                .HasForeignKey(d => d.FacilityId);
        });

        modelBuilder.Entity<PropertyBenefit>(entity =>
        {
            entity.ToTable("PropertyBenefit", "dbo");
            entity.HasKey(e => new { e.Id });
            entity.Property(e => e.Id).HasColumnName("Id");
            entity.Property(e => e.BenefitId).HasColumnName("BenefitID");
            entity.HasOne(d => d.Benefit)
                .WithMany(p => p.PropertyBenefit)
                .HasForeignKey(d => d.BenefitId);
            entity.HasOne(d => d.Property)
                .WithMany(p => p.PropertyBenefit)
                .HasForeignKey(d => d.Id);
        });

        modelBuilder.Entity<Benefit>(entity =>
        {
            entity.ToTable("Benefit", "dbo");
            entity.HasKey(e => new { e.Id });
            entity.Property(e => e.Id).HasColumnName("Id");
            entity.Property(e => e.Description).HasColumnName("Description");
        });

        modelBuilder.Entity<Apartment>(entity =>
        {
            entity.ToTable("apartment", "dbo");
            entity.HasKey(e => new { e.AdsId });
            entity.Property(e => e.AdsId).HasColumnName("ads_id");
            entity.Property(e => e.PropName).HasColumnName("prop_name");
            entity.Property(e => e.CompletionYear).HasColumnName("completion_year");
            entity.Property(e => e.MonthlyRent).HasColumnName("monthly_rent");
            entity.Property(e => e.Location).HasColumnName("location");
            entity.Property(e => e.PropertyType).HasColumnName("property_type");
            entity.Property(e => e.Rooms).HasColumnName("rooms");
            entity.Property(e => e.Parking).HasColumnName("parking");
            entity.Property(e => e.Bathroom).HasColumnName("bathroom");
            entity.Property(e => e.Size).HasColumnName("size");
            entity.Property(e => e.Furnished).HasColumnName("furnished");
            entity.Property(e => e.Facilities).HasColumnName("facilities");
            entity.Property(e => e.AdditionalFacilities).HasColumnName("additional_facilities");
            entity.Property(e => e.Region).HasColumnName("region");
        });

        modelBuilder.Entity<PropertyType>(entity =>
        {
            entity.ToTable("PropertyType", "dbo");
            entity.HasKey(e => new { e.Id });
            entity.Property(e => e.Id).HasColumnName("Id");
            entity.Property(e => e.Type).HasColumnName("Type");
        });

        modelBuilder.Entity<Facility>(entity =>
        {
            entity.ToTable("Facility", "dbo");
            entity.HasKey(e => new { e.Id });
            entity.Property(e => e.Id).HasColumnName("Id");
            entity.Property(e => e.Name).HasColumnName("Name");
            entity.Property(e => e.Category).HasColumnName("Category");
        });

        modelBuilder.Entity<Location>(entity =>
        {
            entity.ToTable("Location", "dbo");
            entity.HasKey(e => new { e.Id });
            entity.Property(e => e.Id).HasColumnName("Id");
            entity.Property(e => e.RegionId).HasColumnName("RegionID");
            entity.Property(e => e.Name).HasColumnName("Name");
            entity.HasOne(d => d.Region)
                .WithMany(p => p.Location)
                .HasForeignKey(d => d.RegionId);
        });

        modelBuilder.Entity<Listing>(entity =>
        {
            entity.ToTable("Listing", "dbo");
            entity.HasKey(e => new { e.Id });
            entity.Property(e => e.Id).HasColumnName("Id");
            entity.Property(e => e.PropertyId).HasColumnName("PropertyID");
            entity.Property(e => e.MonthlyRent).HasColumnName("MonthlyRent");
            entity.Property(e => e.ListedAt).HasColumnName("ListedAt");
            entity.HasOne(d => d.Property)
                .WithMany(p => p.Listing)
                .HasForeignKey(d => d.PropertyId);
        });

        modelBuilder.Entity<Region>(entity =>
        {
            entity.ToTable("Region", "dbo");
            entity.HasKey(e => new { e.Id });
            entity.Property(e => e.Id).HasColumnName("Id");
            entity.Property(e => e.Name).HasColumnName("Name");
        });

    }
}