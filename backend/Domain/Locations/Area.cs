using FitPlatform.Domain.Common;

namespace FitPlatform.Domain.Entities.Locations;

public sealed class Area : SoftDeletableEntity
{
    public Guid CityId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Slug { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    public byte[] RowVersion { get; set; } = [];

    public City City { get; set; } = null!;
}
