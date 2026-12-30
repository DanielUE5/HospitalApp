using HospitalApp.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HospitalApp.Data.Configurations;

public class DoctorDepartmentConfiguration : IEntityTypeConfiguration<DoctorDepartment>
{
    public void Configure(EntityTypeBuilder<DoctorDepartment> builder)
    {
        builder.ToTable("DoctorDepartments");

        builder.HasKey(x => new { x.HospitalId, x.DoctorId, x.DepartmentId });

        builder.Property(x => x.WorkEmail).HasMaxLength(254);

        builder.HasOne(x => x.Doctor)
            .WithMany(x => x.Assignments)
            .HasForeignKey(x => x.DoctorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Membership)
            .WithMany(x => x.DoctorAssignments)
            .HasForeignKey(x => new { x.HospitalId, x.MembershipId })
            .HasPrincipalKey(x => new { x.HospitalId, x.Id })
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Department)
            .WithMany(x => x.DoctorAssignments)
            .HasForeignKey(x => new { x.HospitalId, x.DepartmentId })
            .HasPrincipalKey(x => new { x.HospitalId, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
    }
}
