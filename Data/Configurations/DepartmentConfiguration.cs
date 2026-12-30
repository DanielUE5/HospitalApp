using HospitalApp.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HospitalApp.Data.Configurations;

public class DepartmentConfiguration : IEntityTypeConfiguration<Department>
{
    public void Configure(EntityTypeBuilder<Department> builder)
    {
        builder.ToTable("Departments", table =>
            table.HasCheckConstraint("CK_Departments_NotOwnParent",
                "\"ParentDepartmentId\" IS NULL OR \"ParentDepartmentId\" <> \"Id\""));

        builder.HasKey(x => x.Id);
        builder.HasAlternateKey(x => new { x.HospitalId, x.Id });

        builder.Property(x => x.Code).IsRequired().HasMaxLength(50);
        builder.Property(x => x.Name).IsRequired().HasMaxLength(200);

        builder.HasIndex(x => new { x.HospitalId, x.Code }).IsUnique();

        builder.HasOne(x => x.Hospital)
            .WithMany(x => x.Departments)
            .HasForeignKey(x => x.HospitalId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.ParentDepartment)
            .WithMany(x => x.Subdepartments)
            .HasForeignKey(x => new { x.HospitalId, x.ParentDepartmentId })
            .HasPrincipalKey(x => new { x.HospitalId, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
    }
}
