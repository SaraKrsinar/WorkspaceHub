using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WorkspaceHub.Domain.Entities;

namespace WorkspaceHub.Infrastructure.Persistence.Configurations;

public class WorkspaceTaskConfiguration : IEntityTypeConfiguration<WorkspaceTask>
{
    public void Configure(EntityTypeBuilder<WorkspaceTask> builder)
    {
        builder.ToTable("WorkspaceTasks");

        builder.HasKey(t => t.Id);

        builder.Property(t => t.Title)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(t => t.Description)
            .HasMaxLength(2000);

        builder.Property(t => t.Priority)
            .HasConversion<string>()
            .HasMaxLength(50);

        builder.Property(t => t.Status)
            .HasConversion<string>()
            .HasMaxLength(50);

        // Store tags as a JSON column for flexibility
        builder.Property(t => t.Tags)
            .HasConversion(
                v => string.Join(',', v),
                v => v.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList().AsReadOnly())
            .HasMaxLength(1000);

        builder.HasOne(t => t.AssignedTo)
            .WithMany(u => u.AssignedTasks)
            .HasForeignKey(t => t.AssignedToId)
            .OnDelete(DeleteBehavior.SetNull);

        // Composite index for common query patterns
        builder.HasIndex(t => new { t.TenantId, t.Status });
        builder.HasIndex(t => new { t.TenantId, t.CreatedAt });
        builder.HasIndex(t => t.AssignedToId);

        builder.Ignore(t => t.DomainEvents);
    }
}
