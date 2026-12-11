using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace AutoSchedulerMVC.Models.Configuration
{
    public class SubjectConfiguration : IEntityTypeConfiguration<Subject>
    {
        public void Configure(EntityTypeBuilder<Subject> builder)
        {
            builder.HasKey(s => s.Id);
            builder.Property(s => s.Id).ValueGeneratedOnAdd();
            builder.Property(s => s.Name).HasMaxLength(255).IsRequired();
            builder.HasIndex(s => s.Name).IsUnique();
            builder.Property(s => s.TotalHours).IsRequired();
            builder.ToTable(t => t.HasCheckConstraint("CH_TotalHours_Subject", "TotalHours>0"));

            builder.HasOne(s => s.PreviousSubject).WithMany(s => s.Subjects)
                .HasForeignKey(s => s.PreviousSubjectId).OnDelete(DeleteBehavior.SetNull);
        }
    }
}
