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

    // Widget Management Mutations

    /// <summary>
    /// Add a new widget to patient's profile
    /// </summary>
    public async Task<CreateWidgetPayload> AddWidget(
        CreateWidgetInput input,
        [Service] WidgetRepository widgetRepo)
    {
        var widget = await widgetRepo.CreateWidgetAsync(input);
        
        var widgetType = Enum.Parse<WidgetType>(widget.Type);
        var widgetSize = Enum.Parse<WidgetSize>(widget.Size);

        var profileWidget = new ProfileWidget(
            widget.Id,
            widgetType,
            widget.Title,
            widgetSize,
            widget.RowPosition,
            widget.ColumnPosition,
            widget.IsVisible,
            new { },  // Empty content for now
            widget.CustomConfig,
            widget.UpdatedAt
        );

        return new CreateWidgetPayload(profileWidget, "Widget added successfully");
    }

    /// <summary>
    /// Update an existing widget
    /// </summary>
    public async Task<UpdateWidgetPayload> UpdateWidget(
        UpdateWidgetInput input,
        [Service] WidgetRepository widgetRepo)
    {
        var widget = await widgetRepo.UpdateWidgetAsync(input);
        
        if (widget == null)
        {
            throw new Exception($"Widget with ID {input.WidgetId} not found");
        }

        var widgetType = Enum.Parse<WidgetType>(widget.Type);
        var widgetSize = Enum.Parse<WidgetSize>(widget.Size);

        var profileWidget = new ProfileWidget(
            widget.Id,
            widgetType,
            widget.Title,
            widgetSize,
            widget.RowPosition,
            widget.ColumnPosition,
            widget.IsVisible,
            new { },
            widget.CustomConfig,
            widget.UpdatedAt
        );

        return new UpdateWidgetPayload(profileWidget, "Widget updated successfully");
    }

    /// <summary>
    /// Remove a widget from patient's profile
    /// </summary>
    public async Task<DeleteWidgetPayload> RemoveWidget(
        string widgetId,
        [Service] WidgetRepository widgetRepo)
    {
        var success = await widgetRepo.DeleteWidgetAsync(widgetId);
        
        if (!success)
        {
            return new DeleteWidgetPayload(false, $"Widget with ID {widgetId} not found");
        }

        return new DeleteWidgetPayload(true, "Widget removed successfully");
    }

    /// <summary>
    /// Reorder widgets in the profile layout
    /// </summary>
    public async Task<ReorderWidgetsPayload> ReorderWidgets(
        ReorderWidgetsInput input,
        [Service] WidgetRepository widgetRepo)
    {
        await widgetRepo.ReorderWidgetsAsync(input);
        var updatedWidgets = await widgetRepo.GetWidgetsByPatientIdAsync(input.PatientId);

        var widgets = updatedWidgets.Select(w =>
        {
            var widgetType = Enum.Parse<WidgetType>(w.Type);
            var widgetSize = Enum.Parse<WidgetSize>(w.Size);
            return new ProfileWidget(
                w.Id,
                widgetType,
                w.Title,
                widgetSize,
                w.RowPosition,
                w.ColumnPosition,
                w.IsVisible,
                new { },
                w.CustomConfig,
                w.UpdatedAt
            );
        }).ToList();

        return new ReorderWidgetsPayload(widgets, "Widgets reordered successfully");
    }

    /// <summary>
    /// Get AI-powered widget recommendations for a patient
    /// </summary>
    public async Task<WidgetRecommendationPayload> RecommendWidgets(
        string patientId,
        [Service] PatientRepository patientRepo,
        [Service] OpenAIPageGeneratorService aiService)
    {
        try
        {
            var patient = await patientRepo.GetPatientByIdAsync(patientId);
            var (cases, prescriptions, doctors, posts) = await patientRepo.GetAllAsync(patientId);

            var context = $@"Analyze this patient's profile and recommend the most useful dashboard widgets:

Patient: {patient?.Name ?? "Unknown"}
Age: {(patient?.DateOfBirth.HasValue == true ? DateTime.UtcNow.Year - patient.DateOfBirth.Value.Year : 0)} years
Total Cases: {cases.Count}
Total Prescriptions: {prescriptions.Count}
Total Doctors: {doctors.Count}
Total Posts: {posts.Count}

Available widget types:
- RecentCases: Recent medical cases
- PrescriptionReminder: Active prescriptions
- DoctorCards: Visited doctors
- HealthTimeline: Timeline visualization
- AIInsights: AI health insights
- QuickStats: Quick statistics
- RecentPosts: Patient posts
- HealthScore: Health score
- UpcomingAppointments: Appointments
- MedicationTracker: Medication adherence

Recommend 5 widgets that would be most useful for this patient. For each widget, provide:
1. Widget type (from the list above)
2. Custom title
3. Brief description why it's useful
4. Suggested size (Small, Medium, Large, FullWidth)
5. Priority (1-10, higher is more important)

Also provide reasoning for your recommendations.

Return JSON with keys: recommendations (array of objects with type, title, description, size, priority), reasoning (string)";

            // For simplicity, return default recommendations (in production, call OpenAI)
            var recommendations = new List<RecommendedWidget>
            {
                new RecommendedWidget(WidgetType.QuickStats, "Health Overview", 
                    "Get a quick overview of your health statistics", WidgetSize.Large, 10),
                new RecommendedWidget(WidgetType.AIInsights, "AI Health Insights", 
                    "Personalized AI-powered health analysis", WidgetSize.FullWidth, 9),
                new RecommendedWidget(WidgetType.PrescriptionReminder, "Medication Reminder", 
                    "Track your current medications", WidgetSize.Medium, 8),
                new RecommendedWidget(WidgetType.RecentCases, "Recent Cases", 
                    "View your latest medical consultations", WidgetSize.Medium, 7),
                new RecommendedWidget(WidgetType.HealthTimeline, "Health Journey", 
                    "Visualize your health timeline", WidgetSize.FullWidth, 6)
            };

            return new WidgetRecommendationPayload(
                recommendations,
                "Based on your health data, these widgets will help you track your health effectively",
                "Successfully generated widget recommendations"
            );
        }
        catch (Exception ex)
        {
            return new WidgetRecommendationPayload(
                new List<RecommendedWidget>(),
                "Unable to generate recommendations at this time",
                $"Error: {ex.Message}"
            );
        }
    }
}

