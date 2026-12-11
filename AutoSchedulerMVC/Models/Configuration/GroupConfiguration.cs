using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace AutoSchedulerMVC.Models.Configuration
{
    public class GroupConfiguration : IEntityTypeConfiguration<Group>
    {
        public void Configure(EntityTypeBuilder<Group> builder)
        {
            builder.HasKey(g => g.Id);
            builder.Property(g => g.Id).ValueGeneratedOnAdd();
            builder.Property(g => g.Name).HasMaxLength(20).IsRequired();
            builder.HasIndex(g => g.Name).IsUnique();
            builder.Property(g => g.StudentNumber).IsRequired();
            builder.ToTable(t => t.HasCheckConstraint("CH_StudentNumber_Group", "StudentNumber>0"));

            builder.HasOne(g => g.Specialty).WithMany(s => s.Groups)
                .HasForeignKey(g => g.SpecialtyId)
                .OnDelete(DeleteBehavior.Cascade);
            builder.HasOne(g => g.Course).WithMany(c => c.Groups)
                .HasForeignKey(g => g.CourseId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Property(g => g.SpecialtyId).IsRequired();
            builder.Property(g => g.CourseId).IsRequired();
        }
    }
}
