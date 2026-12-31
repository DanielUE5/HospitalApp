namespace HospitalApp.Models;

public class DoctorDepartment
{
    public Guid HospitalId { get; set; }
    public Guid DoctorId { get; set; }
    public Guid MembershipId { get; set; }
    public Guid DepartmentId { get; set; }
    public string? WorkEmail { get; set; }
    public bool IsActive { get; set; }

    public Doctor Doctor { get; set; } = null!;
    public HospitalMembership Membership { get; set; } = null!;
    public Department Department { get; set; } = null!;
}
