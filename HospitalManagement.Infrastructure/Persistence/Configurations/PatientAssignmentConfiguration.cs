using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HospitalManagement.Infrastructure.Persistence.Configurations;

public class PatientAssignmentConfiguration : IEntityTypeConfiguration<PatientAssignment>
{
    public void Configure(EntityTypeBuilder<PatientAssignment> builder)
    {
        builder.HasKey(e => e.Id);

        builder.Property(e => e.AssignedDate)
            .IsRequired();

        builder.Property(e => e.DischargedAt)
            .IsRequired(false);

        builder.HasIndex(e => e.PatientId);

        builder.HasIndex(e => new { e.DepartmentId, e.AssignedDate });

        builder.HasOne(e => e.Patient)
            .WithMany(p => p.Assignments)
            .HasForeignKey(e => e.PatientId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(e => e.Department)
            .WithMany(d => d.PatientAssignments)
            .HasForeignKey(e => e.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
