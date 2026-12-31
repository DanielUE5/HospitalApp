namespace HospitalApp.Models;

public class HospitalMembership
{
    public Guid Id { get; set; }
    public Guid HospitalId { get; set; }
    public Guid UserId { get; set; }
    public MembershipStatus Status { get; set; } = MembershipStatus.Pending;

    public Hospital Hospital { get; set; } = null!;
    public ApplicationUser User { get; set; } = null!;
    public ICollection<HospitalMembershipRole> Roles { get; } = [];
    public ICollection<DoctorDepartment> DoctorAssignments { get; } = [];
}