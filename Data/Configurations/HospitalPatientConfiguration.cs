using HospitalApp.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HospitalApp.Data.Configurations;

public class HospitalPatientConfiguration : IEntityTypeConfiguration<HospitalPatient>
{
    public void Configure(EntityTypeBuilder<HospitalPatient> builder)
    {
        builder.ToTable("HospitalPatients");

        builder.HasKey(x => x.Id);
        builder.HasAlternateKey(x => new { x.HospitalId, x.Id });

        builder.Property(x => x.LocalPatientNumber).HasMaxLength(64);

        builder.HasIndex(x => new { x.HospitalId, x.PatientId }).IsUnique();
        builder.HasIndex(x => new { x.HospitalId, x.LocalPatientNumber })
            .IsUnique()
            .HasFilter("\"LocalPatientNumber\" IS NOT NULL");

        builder.HasOne(x => x.Hospital)
            .WithMany(x => x.HospitalPatients)
            .HasForeignKey(x => x.HospitalId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Patient)
            .WithMany(x => x.HospitalPatients)
            .HasForeignKey(x => x.PatientId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
