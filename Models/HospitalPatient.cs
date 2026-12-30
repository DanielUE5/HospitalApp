namespace HospitalApp.Models;

public class HospitalPatient
{
    public Guid Id { get; set; }
    public Guid HospitalId { get; set; }
    public Guid PatientId { get; set; }
    public string? LocalPatientNumber { get; set; }

    public Hospital Hospital { get; set; } = null!;
    public Patient Patient { get; set; } = null!;
}