namespace HospitalApp.Models;

public class Specialty
{
    public Guid Id { get; set; }
    public string Code { get; set; } = null!;
    public string Name { get; set; } = null!;

    public ICollection<Doctor> Doctors { get; } = [];
}