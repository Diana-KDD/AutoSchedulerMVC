using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AutoSchedulerMVC.Models.Configuration
{
    public class ScheduleEntryConfiguration : IEntityTypeConfiguration<ScheduleEntry>
    {
        public void Configure(EntityTypeBuilder<ScheduleEntry> builder)
        {
            builder.HasKey(se => se.Id);
            builder.Property(se => se.Id).ValueGeneratedOnAdd();
            builder.Property(c => c.ScheduleVariantId).IsRequired();
            builder.Property(c => c.Day).IsRequired();
            builder.Property(c => c.SlotNumber).IsRequired();
            builder.Property(c => c.TeacherId).IsRequired();
            builder.Property(c => c.SubjectId).IsRequired();
            builder.Property(c => c.GroupId).IsRequired();
            builder.Property(c => c.AuditoryId).IsRequired();
            builder.Property(c => c.IsShortDay).HasDefaultValue(false).IsRequired();

            builder.HasOne(se => se.ScheduleVariant).WithMany(sv => sv.ScheduleEntries)
                .HasForeignKey(c => c.ScheduleVariantId).OnDelete(DeleteBehavior.Cascade);
            builder.HasOne(se => se.Teacher).WithMany(t => t.ScheduleEntries)
                .HasForeignKey(se => se.TeacherId).OnDelete(DeleteBehavior.Cascade);
            builder.HasOne(se => se.Subject).WithMany(s => s.ScheduleEntries)
                .HasForeignKey(se => se.SubjectId).OnDelete(DeleteBehavior.Cascade);
            builder.HasOne(se => se.Group).WithMany(g => g.ScheduleEntries)
                .HasForeignKey(se => se.GroupId).OnDelete(DeleteBehavior.Cascade);
            builder.HasOne(se => se.Auditory).WithMany(a => a.ScheduleEntries)
                .HasForeignKey(se => se.AuditoryId).OnDelete(DeleteBehavior.Cascade);
        }
    }
}
