using FitPlatform.Domain.Common;

namespace FitPlatform.Domain.Entities.Locations;

public sealed class Country : SoftDeletableEntity
{
    public string Name { get; set; } = string.Empty;

    public string Iso2Code { get; set; } = string.Empty;

    public string Iso3Code { get; set; } = string.Empty;

    public string PhoneCode { get; set; } = string.Empty;

    public string DefaultCurrencyCode { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    public byte[] RowVersion { get; set; } = [];

    public ICollection<City> Cities { get; set; } = new List<City>();
}
