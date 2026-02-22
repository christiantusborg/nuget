using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuVian.SharedLibrary.MultiTenancy.Domain;

namespace QuVian.Infrastructure.MultiTenancy.Configurations;

/// <summary>
/// Configures the database schema for the <see cref="ApplicationSession"/> entity,
/// including table mapping, primary key, property constraints, and column types.
/// </summary>
public class ApplicationSessionConfiguration : IEntityTypeConfiguration<ApplicationSession>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<ApplicationSession> builder)
    {
        // Table name
        builder.ToTable("ApplicationSessions");

        // Primary Key
        builder.HasKey(e => e.SessionId);

        // SessionId
        builder.Property(e => e.SessionId)
            .IsRequired()
            .HasColumnName("SessionId");

        // UserId
        builder.Property(e => e.UserId)
            .IsRequired()
            .HasColumnName("UserId");

        // OrganizationId
        builder.Property(e => e.OrganizationId)
            .IsRequired()
            .HasColumnName("OrganizationId");

        // RefreshTokenHashed
        builder.Property(e => e.RefreshTokenHashed)
            .IsRequired()
            .HasMaxLength(512)
            .HasColumnName("RefreshTokenHashed");

        // RefreshTokenExpiresAt
        builder.Property(e => e.RefreshTokenExpiresAt)
            .IsRequired()
            .HasColumnName("RefreshTokenExpiresAt");

        // IpAddressEncrypted
        builder.Property(e => e.IpAddressEncrypted)
            .IsRequired()
            .HasMaxLength(256)
            .HasColumnName("IpAddressEncrypted");

        // UserAgentEncrypted
        builder.Property(e => e.UserAgentEncrypted)
            .IsRequired()
            .HasMaxLength(1024)
            .HasColumnName("UserAgentEncrypted");

        // ActionAt
        builder.Property(e => e.ActionAt)
            .IsRequired()
            .HasColumnName("ActionAt");

        // CreatedAt
        builder.Property(e => e.CreatedAt)
            .IsRequired()
            .HasColumnName("CreatedAt");

        // ModifiedAt
        builder.Property(e => e.ModifiedAt)
            .IsRequired()
            .HasColumnName("ModifiedAt");

        // Optional: Indexes for performance
        builder.HasIndex(e => e.UserId);
        builder.HasIndex(e => e.OrganizationId);
        builder.HasIndex(e => e.RefreshTokenHashed);
    }
}
