using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WorkspaceHub.Domain.Entities;

namespace WorkspaceHub.Infrastructure.Persistence.Configurations;

public class TenantConfiguration : IEntityTypeConfiguration<Tenant>
{
    public void Configure(EntityTypeBuilder<Tenant> builder)
    {
        builder.ToTable("Tenants");

        builder.HasKey(t => t.Id);

        builder.Property(t => t.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(t => t.Slug)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(t => t.Description)
            .HasMaxLength(1000);

        builder.Property(t => t.ContactEmail)
            .HasMaxLength(256);

        builder.Property(t => t.Plan)
            .HasConversion<string>()
            .HasMaxLength(50);

        builder.HasIndex(t => t.Slug).IsUnique();
        builder.HasIndex(t => t.IsActive);

        builder.Ignore(t => t.DomainEvents);
    }
}
