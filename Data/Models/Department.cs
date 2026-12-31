namespace HospitalApp.Models;

public class Department
{
    public Guid Id { get; set; }
    public Guid HospitalId { get; set; }
    public string Code { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public Guid? ParentDepartmentId { get; set; }
    public bool IsActive { get; set; }

    public Hospital Hospital { get; set; } = null!;
    public Department? ParentDepartment { get; set; }
    public ICollection<Department> Subdepartments { get; } = [];
    public ICollection<DoctorDepartment> DoctorAssignments { get; } = [];
}