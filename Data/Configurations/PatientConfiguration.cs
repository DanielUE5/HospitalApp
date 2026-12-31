using HospitalApp.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HospitalApp.Data.Configurations;

public class PatientConfiguration : IEntityTypeConfiguration<Patient>
{
    public void Configure(EntityTypeBuilder<Patient> builder)
    {
        builder.ToTable("Patients");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.PlatformPatientNumber).IsRequired().HasMaxLength(64);
        builder.Property(x => x.Address).HasMaxLength(500);
        builder.Property(x => x.EmergencyContactName).HasMaxLength(300);
        builder.Property(x => x.EmergencyContactPhone).HasMaxLength(32);

        builder.HasIndex(x => x.PlatformPatientNumber).IsUnique();

        builder.HasOne(x => x.Person)
            .WithOne(x => x.Patient)
            .HasForeignKey<Patient>(x => x.PersonId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
