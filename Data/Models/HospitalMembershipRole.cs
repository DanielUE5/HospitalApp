namespace HospitalApp.Models;

public class HospitalMembershipRole
{
    public Guid HospitalId { get; set; }
    public Guid MembershipId { get; set; }
    public required HospitalRole Role { get; set; }

    public HospitalMembership Membership { get; set; } = null!;
}