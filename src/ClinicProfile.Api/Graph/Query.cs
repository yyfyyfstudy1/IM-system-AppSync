using ClinicProfile.Api.Data;

namespace ClinicProfile.Api.Graph;

public class Query
{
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
}

