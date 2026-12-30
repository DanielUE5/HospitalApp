namespace HospitalApp.Models;

public class Doctor
{
    public Guid Id { get; set; }
    public Guid PersonId { get; set; }
    public Guid SpecialtyId { get; set; }

    public Person Person { get; set; } = null!;
    public Specialty Specialty { get; set; } = null!;
    public ICollection<DoctorDepartment> Assignments { get; } = [];
}