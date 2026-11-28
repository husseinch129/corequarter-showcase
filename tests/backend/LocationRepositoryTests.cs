using FitPlatform.Application.Providers;
using FitPlatform.Domain.Entities.Locations;
using FitPlatform.Infrastructure.Persistence;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Showcase.Tests;

public sealed class LocationRepositoryTests
{
    [Fact]
    public async Task CityLookupReturnsActiveNonDeletedCitiesInNameOrderForOneCountry()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:;Foreign Keys=True");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<ApplicationDbContext>().UseSqlite(connection).Options;
        await using var db = new ApplicationDbContext(options);
        await db.Database.EnsureCreatedAsync();
        var parent = new Country { Name = "First", Iso2Code = "XA", Iso3Code = "XXA", DefaultCurrencyCode = "XXX" };
        var other = new Country { Name = "Second", Iso2Code = "XB", Iso3Code = "XXB", DefaultCurrencyCode = "XXX" };
        var west = new City { Name = "West", Slug = "west", Country = parent };
        var east = new City { Name = "East", Slug = "east", Country = parent };
        db.Cities.AddRange(west, east,
            new City { Name = "Inactive", Slug = "inactive", Country = parent, IsActive = false },
            new City { Name = "Deleted", Slug = "deleted", Country = parent, IsDeleted = true },
            new City { Name = "Other", Slug = "other", Country = other });
        await db.SaveChangesAsync();
        db.ChangeTracker.Clear();

        var service = new ReferenceDataService(new ReferenceDataRepository(db));
        var cities = await service.GetCitiesAsync(parent.Id);

        Assert.Collection(cities,
            city => Assert.Equal(new CityResponse(east.Id, parent.Id, "East", "east"), city),
            city => Assert.Equal(new CityResponse(west.Id, parent.Id, "West", "west"), city));
        Assert.Empty(db.ChangeTracker.Entries());
    }

    [Fact]
    public async Task DatabaseRejectsAnAreaWithNoParentCity()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:;Foreign Keys=True");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<ApplicationDbContext>().UseSqlite(connection).Options;
        await using var db = new ApplicationDbContext(options);
        await db.Database.EnsureCreatedAsync();
        db.Areas.Add(new Area { Name = "Orphan", Slug = "orphan", CityId = Guid.NewGuid() });

        var error = await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
        Assert.Equal(787, Assert.IsType<SqliteException>(error.InnerException).SqliteExtendedErrorCode);
    }
}
