using HospitalApp.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HospitalApp.Data.Configurations;

public class ApplicationUserConfiguration : IEntityTypeConfiguration<ApplicationUser>
{
    public void Configure(EntityTypeBuilder<ApplicationUser> builder)
    {
        builder.ToTable("ApplicationUsers");

        builder.HasOne(x => x.Person)
            .WithOne(x => x.User)
            .HasForeignKey<ApplicationUser>(x => x.PersonId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
