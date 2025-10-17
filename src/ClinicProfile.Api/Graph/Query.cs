using ClinicProfile.Api.Data;
using ClinicProfile.Api.Services;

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
    /// Get personalized profile with customizable widgets
    /// </summary>
    public async Task<PersonalizedProfile> PersonalizedProfile(
        string patientId,
        [Service] PatientRepository patientRepo,
        [Service] WidgetRepository widgetRepo,
        [Service] WidgetContentService contentService)
    {
        var patient = await patientRepo.GetPatientByIdAsync(patientId);
        var widgetRows = await widgetRepo.GetWidgetsByPatientIdAsync(patientId);

        var widgets = new List<ProfileWidget>();

        foreach (var row in widgetRows)
        {
            var widgetType = Enum.Parse<WidgetType>(row.Type);
            var widgetSize = Enum.Parse<WidgetSize>(row.Size);
            var content = await contentService.GenerateWidgetContentAsync(patientId, widgetType);

            widgets.Add(new ProfileWidget(
                row.Id,
                widgetType,
                row.Title,
                widgetSize,
                row.RowPosition,
                row.ColumnPosition,
                row.IsVisible,
                content,
                row.CustomConfig,
                row.UpdatedAt
            ));
        }

        return new PersonalizedProfile(
            patientId,
            patient?.Name ?? "Unknown",
            widgets,
            "{\"columns\": 4, \"rowHeight\": 100}",  // Default grid layout
            DateTime.UtcNow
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

    /// <summary>
    /// Get available widget types and their descriptions
    /// </summary>
    public List<object> AvailableWidgets()
    {
        return Enum.GetValues<WidgetType>()
            .Select(type => new
            {
                Type = type.ToString(),
                Title = GetWidgetTitle(type),
                Description = GetWidgetDescription(type),
                DefaultSize = GetDefaultSize(type).ToString()
            })
            .Cast<object>()
            .ToList();
    }

    private string GetWidgetTitle(WidgetType type) => type switch
    {
        WidgetType.RecentCases => "Recent Medical Cases",
        WidgetType.PrescriptionReminder => "Active Prescriptions",
        WidgetType.DoctorCards => "My Doctors",
        WidgetType.HealthTimeline => "Health Timeline",
        WidgetType.AIInsights => "AI Health Insights",
        WidgetType.QuickStats => "Quick Stats",
        WidgetType.RecentPosts => "Recent Posts",
        WidgetType.HealthScore => "Health Score",
        WidgetType.UpcomingAppointments => "Upcoming Appointments",
        WidgetType.MedicationTracker => "Medication Tracker",
        _ => "Widget"
    };

    private string GetWidgetDescription(WidgetType type) => type switch
    {
        WidgetType.RecentCases => "View your recent medical cases and diagnoses",
        WidgetType.PrescriptionReminder => "Track your active prescriptions and medications",
        WidgetType.DoctorCards => "See your healthcare providers",
        WidgetType.HealthTimeline => "Visual timeline of your health journey",
        WidgetType.AIInsights => "AI-powered health analysis and recommendations",
        WidgetType.QuickStats => "Overview of your health statistics",
        WidgetType.RecentPosts => "Your latest health posts and notes",
        WidgetType.HealthScore => "Your overall health score and grade",
        WidgetType.UpcomingAppointments => "See your scheduled appointments",
        WidgetType.MedicationTracker => "Track medication adherence",
        _ => "Custom widget"
    };

    private WidgetSize GetDefaultSize(WidgetType type) => type switch
    {
        WidgetType.AIInsights => WidgetSize.FullWidth,
        WidgetType.HealthTimeline => WidgetSize.FullWidth,
        WidgetType.QuickStats => WidgetSize.Large,
        _ => WidgetSize.Medium
    };
}

