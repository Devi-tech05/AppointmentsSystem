using PatientsApi.Models;

namespace PatientsApi.Data;

public static class PatientRepository
{
    private static readonly List<Patient> Patients =
    [
        new Patient
        {
            PatientId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
            FirstName = "John",
            LastName = "Doe",
            DateOfBirth = new DateTime(1995, 3, 12),
            Gender = "Male",
            ContactNumber = "+995555123123",
            Email = "john.doe@test.com"
        }
    ];

    public static Patient? GetPatient(Guid id)
        => Patients.FirstOrDefault(p => p.PatientId == id);
}