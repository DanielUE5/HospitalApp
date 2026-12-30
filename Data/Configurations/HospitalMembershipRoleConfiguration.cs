using HospitalApp.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HospitalApp.Data.Configurations;

public class HospitalMembershipRoleConfiguration : IEntityTypeConfiguration<HospitalMembershipRole>
{
    public void Configure(EntityTypeBuilder<HospitalMembershipRole> builder)
    {
        builder.ToTable("HospitalMembershipRoles", table =>
            table.HasCheckConstraint("CK_HospitalMembershipRoles_Role",
                "\"Role\" IN ('Doctor', 'HospitalAdministrator')"));

        builder.HasKey(x => new { x.HospitalId, x.MembershipId, x.Role });

        builder.Property(x => x.Role).HasConversion<string>().HasMaxLength(32);

        builder.HasOne(x => x.Membership)
            .WithMany(x => x.Roles)
            .HasForeignKey(x => new { x.HospitalId, x.MembershipId })
            .HasPrincipalKey(x => new { x.HospitalId, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
    }
}
