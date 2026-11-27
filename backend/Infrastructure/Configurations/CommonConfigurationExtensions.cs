using FitPlatform.Domain.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitPlatform.Infrastructure.Persistence.Configurations;

internal static class CommonConfigurationExtensions
{
    public static void ConfigureAuditProperties<TEntity>(
        this EntityTypeBuilder<TEntity> builder)
        where TEntity : class, IAuditableEntity
    {
        builder.Property(entity => entity.CreatedAt)
            .HasPrecision(0)
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.Property(entity => entity.UpdatedAt)
            .HasPrecision(0)
            .HasDefaultValueSql("CURRENT_TIMESTAMP");
    }

    public static void ConfigureSoftDelete<TEntity>(
        this EntityTypeBuilder<TEntity> builder)
        where TEntity : class, ISoftDeletable
    {
        builder.ConfigureAuditProperties();

        builder.Property(entity => entity.IsDeleted)
            .HasDefaultValue(false);

        builder.Property(entity => entity.DeletedAt)
            .HasPrecision(0);

        builder.HasQueryFilter(entity => !entity.IsDeleted);
    }
}
