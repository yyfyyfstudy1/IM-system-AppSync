using ClinicProfile.Api.Data;

namespace ClinicProfile.Api.Graph;

public class Mutation
{
    /// <summary>
    /// Create a new patient record
    /// </summary>
    public async Task<CreatePatientPayload> CreatePatient(
        CreatePatientInput input,
        [Service] PatientRepository repo)
    {
        var patient = await repo.CreatePatientAsync(input);
        return new CreatePatientPayload(patient, "Patient created successfully");
    }

    /// <summary>
    /// Update an existing patient record
    /// Only the fields provided in the input will be updated
    /// </summary>
    public async Task<UpdatePatientPayload> UpdatePatient(
        UpdatePatientInput input,
        [Service] PatientRepository repo)
    {
        var patient = await repo.UpdatePatientAsync(input);
        
        if (patient == null)
        {
            throw new Exception($"Patient with ID {input.Id} not found");
        }

        return new UpdatePatientPayload(patient, "Patient updated successfully");
    }

    /// <summary>
    /// Delete a patient record by ID
    /// WARNING: This is a hard delete operation
    /// </summary>
    public async Task<DeletePatientPayload> DeletePatient(
        string patientId,
        [Service] PatientRepository repo)
    {
        var success = await repo.DeletePatientAsync(patientId);
        
        if (!success)
        {
            return new DeletePatientPayload(false, $"Patient with ID {patientId} not found");
        }

        return new DeletePatientPayload(true, "Patient deleted successfully");
    }
}

