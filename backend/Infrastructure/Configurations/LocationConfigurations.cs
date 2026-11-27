using FitPlatform.Domain.Entities.Locations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitPlatform.Infrastructure.Persistence.Configurations;

internal sealed class CountryConfiguration : IEntityTypeConfiguration<Country>
{
    public void Configure(EntityTypeBuilder<Country> builder)
    {
        builder.ToTable("Countries", table =>
        {
            table.HasCheckConstraint("CK_Countries_Iso2Code_Length", "length([Iso2Code]) = 2");
            table.HasCheckConstraint("CK_Countries_Iso3Code_Length", "length([Iso3Code]) = 3");
            table.HasCheckConstraint("CK_Countries_CurrencyCode_Length", "length([DefaultCurrencyCode]) = 3");
        });

        builder.ConfigureSoftDelete();

        builder.Property(country => country.Name)
            .HasMaxLength(120)
            .IsRequired();

        builder.Property(country => country.Iso2Code)
            .HasMaxLength(2)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(country => country.Iso3Code)
            .HasMaxLength(3)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(country => country.PhoneCode)
            .HasMaxLength(8)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(country => country.DefaultCurrencyCode)
            .HasMaxLength(3)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(country => country.RowVersion)
            .IsConcurrencyToken().ValueGeneratedNever();

        builder.HasIndex(country => country.Iso2Code)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

        builder.HasIndex(country => country.Name);
    }
}

internal sealed class CityConfiguration : IEntityTypeConfiguration<City>
{
    public void Configure(EntityTypeBuilder<City> builder)
    {
        builder.ToTable("Cities");
        builder.ConfigureSoftDelete();

        builder.Property(city => city.Name)
            .HasMaxLength(120)
            .IsRequired();

        builder.Property(city => city.Slug)
            .HasMaxLength(140)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(city => city.RowVersion)
            .IsConcurrencyToken().ValueGeneratedNever();

        builder.HasIndex(city => new { city.CountryId, city.Slug })
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

        builder.HasIndex(city => new { city.CountryId, city.IsActive });

        builder.HasOne(city => city.Country)
            .WithMany(country => country.Cities)
            .HasForeignKey(city => city.CountryId)
            .OnDelete(DeleteBehavior.Restrict);

    }
}

internal sealed class AreaConfiguration : IEntityTypeConfiguration<Area>
{
    public void Configure(EntityTypeBuilder<Area> builder)
    {
        builder.ToTable("Areas");
        builder.ConfigureSoftDelete();

        builder.Property(area => area.Name)
            .HasMaxLength(120)
            .IsRequired();

        builder.Property(area => area.Slug)
            .HasMaxLength(140)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(area => area.RowVersion)
            .IsConcurrencyToken().ValueGeneratedNever();

        builder.HasIndex(area => new { area.CityId, area.Slug })
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

        builder.HasIndex(area => new { area.CityId, area.IsActive });

        builder.HasOne(area => area.City)
            .WithMany(city => city.Areas)
            .HasForeignKey(area => area.CityId)
            .OnDelete(DeleteBehavior.Restrict);

    }
}
