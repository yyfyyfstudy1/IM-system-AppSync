using ClinicProfile.Api.Data;
using ClinicProfile.Api.Services;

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

    /// <summary>
    /// Generate a custom page using AI based on user description
    /// Supports multiple page types: html, markdown, react, dashboard
    /// </summary>
    public async Task<GeneratePagePayload> GeneratePage(
        GeneratePageInput input,
        [Service] OpenAIPageGeneratorService aiService)
    {
        var result = await aiService.GeneratePageAsync(input.Description, input.PageType);
        
        return new GeneratePagePayload(
            result.Success,
            result.Content,
            result.PageType,
            result.TokensUsed,
            result.Message
        );
    }

    /// <summary>
    /// Get AI-powered page suggestions based on patient context
    /// </summary>
    public async Task<PageSuggestionsPayload> GetPageSuggestions(
        string patientId,
        [Service] PatientRepository patientRepo,
        [Service] OpenAIPageGeneratorService aiService)
    {
        // Get patient data to provide context
        var patient = await patientRepo.GetPatientByIdAsync(patientId);
        var (cases, prescriptions, doctors, posts) = await patientRepo.GetAllAsync(patientId);

        var context = $@"Patient: {patient?.Name ?? "Unknown"}
Cases: {cases.Count} total
Prescriptions: {prescriptions.Count} total
Doctors visited: {doctors.Count}
Posts created: {posts.Count}";

        var suggestions = await aiService.GeneratePageSuggestionsAsync(context);
        
        return new PageSuggestionsPayload(
            suggestions,
            $"Generated {suggestions.Count} page suggestions"
        );
    }
}

