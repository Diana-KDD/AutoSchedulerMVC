using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AutoSchedulerMVC.Models.Configuration
{
    public class ScheduleVariantConfiguration : IEntityTypeConfiguration<ScheduleVariant>
    {
        public void Configure(EntityTypeBuilder<ScheduleVariant> builder)
        {
            builder.HasKey(sv => sv.Id);
            builder.Property(sv => sv.Id).ValueGeneratedOnAdd();
            builder.Property(sv => sv.Name).HasMaxLength(50).IsRequired();
            builder.HasIndex(sv => sv.Name).IsUnique();
            builder.Property(sv => sv.Fitness).IsRequired();
            builder.Property(sv => sv.AtCreate).IsRequired();
            builder.Property(sv => sv.IsChosen).HasDefaultValue(false).IsRequired();

        }
    }
}
