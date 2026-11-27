using FitPlatform.Domain.Common;

namespace FitPlatform.Domain.Entities.Locations;

public sealed class City : SoftDeletableEntity
{
    public Guid CountryId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Slug { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    public byte[] RowVersion { get; set; } = [];

    public Country Country { get; set; } = null!;

    public ICollection<Area> Areas { get; set; } = new List<Area>();
}
