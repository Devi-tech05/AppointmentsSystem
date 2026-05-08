using Doctors.Api.Models;

namespace Doctors.Api.Data;

public static class DoctorRepository
{
    private static readonly List<Doctor> Doctors =
    [
        new Doctor
        {
            DoctorId = Guid.Parse("11111111-1111-1111-1111-111111111111"),
            FirstName = "Anna",
            LastName = "Smith",
            Specialty = "Cardiology",
        },
        new Doctor
        {
            DoctorId = Guid.Parse("22222222-2222-2222-2222-222222222222"),
            FirstName = "David",
            LastName = "Brown",
            Specialty = "Neurology",
        }
    ];

    public static Doctor? GetDoctor(Guid id)
        => Doctors.FirstOrDefault(d => d.DoctorId == id);
}