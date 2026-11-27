using FitPlatform.Application.Providers;
using Microsoft.EntityFrameworkCore;

namespace FitPlatform.Infrastructure.Persistence;

public sealed class ReferenceDataRepository(ApplicationDbContext dbContext) : IReferenceDataRepository
{
    public async Task<IReadOnlyCollection<CountryResponse>> GetCountriesAsync(CancellationToken cancellationToken = default)
    {
        return await dbContext.Countries.AsNoTracking().Where(item => item.IsActive).OrderBy(item => item.Name)
            .Select(item => new CountryResponse(item.Id, item.Name, item.Iso2Code)).ToArrayAsync(cancellationToken);
    }

    public async Task<IReadOnlyCollection<CityResponse>> GetCitiesAsync(Guid countryId, CancellationToken cancellationToken = default)
    {
        return await dbContext.Cities.AsNoTracking().Where(item => item.IsActive && item.CountryId == countryId).OrderBy(item => item.Name)
            .Select(item => new CityResponse(item.Id, item.CountryId, item.Name, item.Slug)).ToArrayAsync(cancellationToken);
    }

    public async Task<IReadOnlyCollection<AreaResponse>> GetAreasAsync(Guid cityId, CancellationToken cancellationToken = default)
    {
        return await dbContext.Areas.AsNoTracking().Where(item => item.IsActive && item.CityId == cityId).OrderBy(item => item.Name)
            .Select(item => new AreaResponse(item.Id, item.CityId, item.Name, item.Slug)).ToArrayAsync(cancellationToken);
    }
}
