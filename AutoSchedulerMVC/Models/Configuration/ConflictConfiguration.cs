using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AutoSchedulerMVC.Models.Configuration
{
    public class ConflictConfiguration : IEntityTypeConfiguration<Conflict>
    {
        public void Configure(EntityTypeBuilder<Conflict> builder)
        {
            builder.HasKey(c => c.Id);
            builder.Property(c => c.Id).ValueGeneratedOnAdd();
            builder.Property(c => c.ScheduleVariantId).IsRequired();
            builder.Property(c => c.Entity).IsRequired();
            builder.Property(c => c.Description).IsRequired();

            builder.HasOne(c => c.ScheduleVariant).WithMany(sv => sv.Conflicts)
                .HasForeignKey(c => c.ScheduleVariantId).OnDelete(DeleteBehavior.Cascade);

        }
    }
}
