using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskManager.Core.Entites;

namespace TaskManager.Infrastructure.Data.Configuration
{
    public class TaskItemConfiguration : IEntityTypeConfiguration<TaskItem>
    {
        public void Configure(EntityTypeBuilder<TaskItem> builder)
        {
            builder.ToTable("TaskItems");

            builder.HasKey(t => t.Id);
            builder.Property(t => t.Id).HasColumnName("id");

            builder.Property(t => t.Title)
                .IsRequired()
                .HasMaxLength(150)
                .HasColumnName("title");

            builder.Property(t => t.Description)
                .HasMaxLength(500)
                .HasColumnName("description");

            builder.Property(t => t.Status)
                .IsRequired()
                .HasColumnName("status");

            builder.Property(t => t.DueDate)
                .HasColumnName("due_date");

            builder.Property(t => t.ProjectId)
                .HasColumnName("project_id");
        }
    }
}
