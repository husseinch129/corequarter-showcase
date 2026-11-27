using FitPlatform.Domain.Entities.Locations;
using FitPlatform.Infrastructure.Persistence;

internal static class DemoData
{
    public static async Task InitializeAsync(ApplicationDbContext context)
    {
        await context.Database.EnsureCreatedAsync();
        var country = new Country { Name = "Example Country", Iso2Code = "XX",
            Iso3Code = "XXX", PhoneCode = "+0", DefaultCurrencyCode = "XXX" };
        var city = new City { Name = "Example City", Slug = "example-city" };
        city.Areas.Add(new Area { Name = "Example District", Slug = "example-district" });
        country.Cities.Add(city);
        context.Countries.Add(country);
        await context.SaveChangesAsync();
    }
}
