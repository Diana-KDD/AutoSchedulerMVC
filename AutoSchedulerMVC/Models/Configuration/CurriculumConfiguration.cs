using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AutoSchedulerMVC.Models.Configuration
{
    public class CurriculumConfiguration : IEntityTypeConfiguration<Curriculum>
    {
        public void Configure(EntityTypeBuilder<Curriculum> builder)
        {
            builder.HasKey(c => c.Id);
            builder.Property(c => c.Id).ValueGeneratedOnAdd();
            builder.Property(c => c.HoursAkademPerWeek).IsRequired();
            builder.Property(c => c.HalfYear).IsRequired();
            builder.Property(c => c.Part).IsRequired();
            builder.ToTable(t => t.HasCheckConstraint("HC_HoursAkademPerWeek_Curriculum", "HoursAkademPerWeek>0"));

            builder.HasOne(c => c.Specialty).WithMany(s => s.Curriculums)
                .HasForeignKey(c => c.SpecialtyId)
                .OnDelete(DeleteBehavior.Cascade);
            builder.HasOne(c => c.Course).WithMany(c => c.Curriculums)
                .HasForeignKey(c => c.CourseId)
                .OnDelete(DeleteBehavior.Cascade);
            builder.HasOne(c => c.Subject).WithMany(s => s.Curriculums)
                .HasForeignKey(с => с.SubjectId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Property(c => c.SpecialtyId).IsRequired();
            builder.Property(c => c.CourseId).IsRequired();
            builder.Property(c => c.SubjectId).IsRequired();
        }
    }
}
