using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskManagement.Core.Entities;

namespace TaskManagement.Infrastructure.Configurations;

public class TaskItemConfiguration : IEntityTypeConfiguration<TaskItem>
{
    public void Configure(EntityTypeBuilder<TaskItem> builder)
    {
        builder.HasKey(task => task.Id);
        builder.Property(task => task.Title)
            .IsRequired()
            .HasMaxLength(100);
        builder.Property(task => task.Description)
            .HasMaxLength(500);
        builder.Property(task => task.CreatedAt)
            .HasDefaultValueSql("GETDATE()");
    }
}
