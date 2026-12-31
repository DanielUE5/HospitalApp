namespace HospitalApp.Models;

public class Person
{
    public Guid Id { get; set; }
    public string FirstName { get; set; } = null!;
    public string? MiddleName { get; set; }
    public string LastName { get; set; } = null!;
    public DateOnly? DateOfBirth { get; set; }
    public string? Gender { get; set; }
    public string? ContactPhone { get; set; }

    public ApplicationUser User { get; set; } = null!;
    public Patient? Patient { get; set; }
    public Doctor? Doctor { get; set; }
}