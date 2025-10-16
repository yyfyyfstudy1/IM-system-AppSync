using ClinicProfile.Api.Data;

namespace ClinicProfile.Api.Graph;

public class Query
{
    /// <summary>
    /// Get patient profile with related cases, prescriptions, doctors, and posts
    /// </summary>
    public async Task<PatientProfile> PatientProfile(string patientId, [Service] PatientRepository repo)
    {
        var (cases, prescriptions, doctors, posts) = await repo.GetAllAsync(patientId);

        return new PatientProfile(
            PatientId: patientId,
            Cases: cases,
            Prescriptions: prescriptions,
            VisitedDoctors: doctors,
            Posts: posts,
            UpdatedAt: DateTime.UtcNow
        );
    }

    /// <summary>
    /// Get a single patient by ID
    /// </summary>
    public async Task<Patient?> Patient(string patientId, [Service] PatientRepository repo)
    {
        return await repo.GetPatientByIdAsync(patientId);
    }

    /// <summary>
    /// Get all patients
    /// </summary>
    public async Task<List<Patient>> Patients([Service] PatientRepository repo)
    {
        return await repo.GetAllPatientsAsync();
    }
}

