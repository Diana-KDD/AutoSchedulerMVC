using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AutoSchedulerMVC.Models.Configuration
{
    public class SubjectEquipmentsConfiguration : IEntityTypeConfiguration<SubjectEquipments>
    {
        public void Configure(EntityTypeBuilder<SubjectEquipments> builder)
        {
            builder.HasKey(se => new { se.SubjectId, se.EquipmentId});
            
            builder.HasOne(se => se.Subject).WithMany(s => s.SubjectEquipments)
                .HasForeignKey(se => se.SubjectId).OnDelete(DeleteBehavior.Cascade);
            builder.HasOne(ts => ts.Equipment).WithMany(t => t.SubjectEquipments)
                .HasForeignKey(ts => ts.EquipmentId).OnDelete(DeleteBehavior.Cascade);
        }
    }
}
