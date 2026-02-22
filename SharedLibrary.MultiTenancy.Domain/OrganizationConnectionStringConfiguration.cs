using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace QuVian.SharedLibrary.MultiTenancy.Domain;

/// <summary>
/// Configures the database schema for the <see cref="OrganizationConnectionString"/> entity,
/// including table mapping, keys, property constraints, and column types.
/// </summary>
public class OrganizationConnectionStringConfiguration : IEntityTypeConfiguration<OrganizationConnectionString>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<OrganizationConnectionString> builder)
    {
        // Table mapping
        builder.ToTable("OrganizationConnectionStrings");

        // Primary key
        builder.HasKey(e => e.OrganizationId);

        // OrganizationId is required and acts as the primary key
        builder.Property(e => e.OrganizationId)
            .IsRequired()
            .HasColumnName("OrganizationId");

        // Encrypted connection string is required with a reasonable max length
        builder.Property(e => e.ConnectionStringEncrypted)
            .IsRequired()
            .HasMaxLength(2048)
            .HasColumnName("ConnectionStringEncrypted");
    }
}