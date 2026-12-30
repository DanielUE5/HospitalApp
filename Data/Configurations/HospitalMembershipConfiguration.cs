using HospitalApp.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HospitalApp.Data.Configurations;

public class HospitalMembershipConfiguration : IEntityTypeConfiguration<HospitalMembership>
{
    public void Configure(EntityTypeBuilder<HospitalMembership> builder)
    {
        builder.ToTable("HospitalMemberships", table =>
            table.HasCheckConstraint("CK_HospitalMemberships_Status",
                "\"Status\" IN ('Pending', 'Active', 'Suspended')"));

        builder.HasKey(x => x.Id);
        builder.HasAlternateKey(x => new { x.HospitalId, x.Id });

        builder.Property(x => x.Status).HasConversion<string>().HasMaxLength(32);

        builder.HasIndex(x => new { x.HospitalId, x.UserId }).IsUnique();

        builder.HasOne(x => x.Hospital)
            .WithMany(x => x.Memberships)
            .HasForeignKey(x => x.HospitalId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.User)
            .WithMany(x => x.Memberships)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
