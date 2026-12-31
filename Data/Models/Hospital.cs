namespace HospitalApp.Models;

public class Hospital
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;
    public string Slug { get; set; } = null!;
    public string City { get; set; } = null!;
    public string Address { get; set; } = null!;
    public string ContactPhone { get; set; } = null!;
    public string ContactEmail { get; set; } = null!;

    public HospitalStatus Status { get; set; }
        = HospitalStatus.Draft;

    public ICollection<HospitalMembership> Memberships { get; } = [];
    public ICollection<HospitalPatient> HospitalPatients { get; } = [];
    public ICollection<Department> Departments { get; } = [];
}