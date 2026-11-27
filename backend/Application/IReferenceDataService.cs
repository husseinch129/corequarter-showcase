namespace FitPlatform.Application.Providers;

public interface IReferenceDataService
{
    Task<IReadOnlyCollection<CountryResponse>> GetCountriesAsync(
        CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<CityResponse>> GetCitiesAsync(
        Guid countryId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<AreaResponse>> GetAreasAsync(
        Guid cityId,
        CancellationToken cancellationToken = default);
}
