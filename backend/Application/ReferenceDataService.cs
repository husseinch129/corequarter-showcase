namespace FitPlatform.Application.Providers;

public sealed class ReferenceDataService(IReferenceDataRepository repository) : IReferenceDataService
{
    public Task<IReadOnlyCollection<CountryResponse>> GetCountriesAsync(CancellationToken cancellationToken = default) => repository.GetCountriesAsync(cancellationToken);
    public Task<IReadOnlyCollection<CityResponse>> GetCitiesAsync(Guid countryId, CancellationToken cancellationToken = default) => repository.GetCitiesAsync(countryId, cancellationToken);
    public Task<IReadOnlyCollection<AreaResponse>> GetAreasAsync(Guid cityId, CancellationToken cancellationToken = default) => repository.GetAreasAsync(cityId, cancellationToken);
}
