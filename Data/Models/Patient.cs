namespace HospitalApp.Models;

public class Patient
{
    public Guid Id { get; set; }
    public Guid PersonId { get; set; }
    public string PlatformPatientNumber { get; set; } = null!;
    public string? Address { get; set; }
    public string? EmergencyContactName { get; set; }
    public string? EmergencyContactPhone { get; set; }

    public Person Person { get; set; } = null!;
    public ICollection<HospitalPatient> HospitalPatients { get; } = [];
}