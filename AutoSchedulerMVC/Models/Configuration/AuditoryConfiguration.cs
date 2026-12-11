using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AutoSchedulerMVC.Models.Configuration
{
    public class AuditoryConfiguration : IEntityTypeConfiguration<Auditory>
    {
        public void Configure(EntityTypeBuilder<Auditory> builder)
        {
            builder.HasKey(a => a.Id);
            builder.Property(a => a.Id).ValueGeneratedOnAdd();
            builder.Property(a => a.Name).HasMaxLength(20).IsRequired();
            builder.HasIndex(a => a.Name).IsUnique();
            builder.Property(a => a.SeatsQuantity).IsRequired();
            builder.ToTable(a => a.HasCheckConstraint("CH_SeatsQuantity_Auditory", "SeatsQuantity>0"));
        }
    }
}
