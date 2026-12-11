using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AutoSchedulerMVC.Models.Configuration
{
    public class TeacherConfiguration : IEntityTypeConfiguration<Teacher>
    {
        public void Configure(EntityTypeBuilder<Teacher> builder)
        {
            {
                builder.HasKey(t => t.Id);
                builder.Property(t => t.Id).ValueGeneratedOnAdd();
                builder.Property(t => t.LastName).HasMaxLength(50).IsRequired();
                builder.Property(t => t.FirstName).HasMaxLength(50).IsRequired();
                builder.Property(t => t.MiddleName).HasMaxLength(50);
                builder.Property(t => t.NumberMinLessonsWeek).IsRequired();
                builder.Property(t => t.NumberMaxLessonsWeek).IsRequired();
                builder.ToTable(t => t.HasCheckConstraint("CH_NumberMinLessonsWeek_Teacher", "NumberMinLessonsWeek>0"));
                builder.ToTable(t => t.HasCheckConstraint("CH_NumberMaxLessonsWeek_Teacher", "NumberMaxLessonsWeek > NumberMinLessonsWeek"));
            }
        }
    }
}
