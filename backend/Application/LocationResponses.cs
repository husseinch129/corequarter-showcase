namespace FitPlatform.Application.Providers;

public sealed record CountryResponse(Guid Id, string Name, string Iso2Code);

public sealed record CityResponse(Guid Id, Guid CountryId, string Name, string Slug);

public sealed record AreaResponse(Guid Id, Guid CityId, string Name, string Slug);
