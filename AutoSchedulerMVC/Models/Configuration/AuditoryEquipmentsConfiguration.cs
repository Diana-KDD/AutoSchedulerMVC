using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AutoSchedulerMVC.Models.Configuration
{
    public class AuditoryEquipmentsConfiguration : IEntityTypeConfiguration<AuditoryEquipments>
    {
        public void Configure(EntityTypeBuilder<AuditoryEquipments> builder)
        {
            builder.HasKey(ae => new { ae.AuditoryId, ae.EquipmentId });

            builder.HasOne(ae => ae.Auditory).WithMany(a => a.AuditoryEquipments)
            .HasForeignKey(ae => ae.AuditoryId).OnDelete(DeleteBehavior.Cascade);
            builder.HasOne(ae => ae.Equipment).WithMany(e => e.AuditoryEquipments)
            .HasForeignKey(ae => ae.EquipmentId).OnDelete(DeleteBehavior.Cascade);
        }
    }
}
