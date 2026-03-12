using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HospitalManagement.Infrastructure.Persistence.Configurations;

public class DepartmentConfiguration : IEntityTypeConfiguration<Department>
{
    public void Configure(EntityTypeBuilder<Department> builder)
    {
        builder.HasKey(e => e.Id);

        builder.Property(e => e.ShortName)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(e => e.LongName)
            .IsRequired()
            .HasMaxLength(255);

        builder.HasIndex(e => e.ShortName)
            .IsUnique();

        builder.HasMany(e => e.PatientAssignments)
            .WithOne(a => a.Department)
            .HasForeignKey(a => a.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
