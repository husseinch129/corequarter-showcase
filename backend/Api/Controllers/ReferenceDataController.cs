using FitPlatform.Application.Providers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FitPlatform.API.Controllers;

[ApiController]
[AllowAnonymous]
[Route("api/reference")]
public sealed class ReferenceDataController(IReferenceDataService service) : ControllerBase
{
    [HttpGet("countries")]
    public Task<IReadOnlyCollection<CountryResponse>> GetCountries(CancellationToken cancellationToken) => service.GetCountriesAsync(cancellationToken);

    [HttpGet("countries/{countryId:guid}/cities")]
    public Task<IReadOnlyCollection<CityResponse>> GetCities(Guid countryId, CancellationToken cancellationToken) => service.GetCitiesAsync(countryId, cancellationToken);

    [HttpGet("cities/{cityId:guid}/areas")]
    public Task<IReadOnlyCollection<AreaResponse>> GetAreas(Guid cityId, CancellationToken cancellationToken) => service.GetAreasAsync(cityId, cancellationToken);
}
