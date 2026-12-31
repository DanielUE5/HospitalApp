using Microsoft.AspNetCore.Identity;

namespace HospitalApp.Models;

public class ApplicationUser : IdentityUser<Guid>
{
    public Guid PersonId { get; set; }

    public Person Person { get; set; } = null!;
    public ICollection<HospitalMembership> Memberships { get; } = [];
}