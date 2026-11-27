namespace FitPlatform.Domain.Common;

public interface ISoftDeletable : IAuditableEntity
{
    bool IsDeleted { get; set; }

    DateTimeOffset? DeletedAt { get; set; }
}
