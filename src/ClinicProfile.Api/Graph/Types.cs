namespace ClinicProfile.Api.Graph;

// Query return types

public record PatientProfile(
    string PatientId,
    IReadOnlyList<CaseItem> Cases,
    IReadOnlyList<PrescriptionItem> Prescriptions,
    IReadOnlyList<DoctorVisitItem> VisitedDoctors,
    IReadOnlyList<PostItem> Posts,
    DateTime UpdatedAt
);

public record Patient(
    string Id,
    string Name,
    string? Email,
    string? Phone,
    DateTime? DateOfBirth,
    string? Gender,
    string? Address,
    DateTime CreatedAt,
    DateTime UpdatedAt
);

public record CaseItem(string Id, string Hospital, DateTime? Date, string? Summary);
public record PrescriptionItem(string Id, string Drug, string Dosage, DateTime? IssuedAt);
public record DoctorVisitItem(string DoctorId, string DoctorName, string Department, DateTime? LastVisitAt);
public record PostItem(string Id, string Title, string? Excerpt, DateTime? PublishedAt);

// Mutation input types

public record CreatePatientInput(
    string Name,
    string? Email,
    string? Phone,
    DateTime? DateOfBirth,
    string? Gender,
    string? Address
);

public record UpdatePatientInput(
    string Id,
    string? Name,
    string? Email,
    string? Phone,
    DateTime? DateOfBirth,
    string? Gender,
    string? Address
);

// Mutation result types

public record CreatePatientPayload(Patient Patient, string Message);
public record UpdatePatientPayload(Patient Patient, string Message);
public record DeletePatientPayload(bool Success, string Message);

// AI Page Generation types

public record GeneratePageInput(
    string Description,
    string PageType = "html"  // html, markdown, react, dashboard
);

public record GeneratePagePayload(
    bool Success,
    string Content,
    string PageType,
    int TokensUsed,
    string Message
);

public record PageSuggestionsPayload(
    List<string> Suggestions,
    string Message
);

// Profile Widget System

/// <summary>
/// Widget types available for patient profile
/// </summary>
public enum WidgetType
{
    RecentCases,           // Recent medical cases
    PrescriptionReminder,  // Active prescriptions
    DoctorCards,          // Visited doctors
    HealthTimeline,       // Timeline visualization
    AIInsights,           // AI-generated health insights
    QuickStats,           // Quick statistics
    RecentPosts,          // Patient's recent posts
    HealthScore,          // Overall health score
    UpcomingAppointments, // Future appointments
    MedicationTracker     // Medication adherence
}

/// <summary>
/// Widget size options
/// </summary>
public enum WidgetSize
{
    Small,    // 1x1
    Medium,   // 2x1 or 1x2
    Large,    // 2x2 or full width
    FullWidth // Spans entire width
}

/// <summary>
/// Profile widget configuration and content
/// </summary>
public record ProfileWidget(
    string Id,
    WidgetType Type,
    string Title,
    WidgetSize Size,
    int Row,
    int Column,
    bool IsVisible,
    object Content,  // Dynamic content based on widget type
    string? CustomConfig,  // JSON config for customization
    DateTime UpdatedAt
);

/// <summary>
/// Complete personalized profile with widgets
/// </summary>
public record PersonalizedProfile(
    string PatientId,
    string PatientName,
    List<ProfileWidget> Widgets,
    string LayoutConfig,  // JSON describing layout
    DateTime UpdatedAt
);

/// <summary>
/// Widget content types
/// </summary>
public record RecentCasesContent(List<CaseItem> Cases, int TotalCount);
public record PrescriptionReminderContent(List<PrescriptionItem> ActivePrescriptions, int ExpiringCount);
public record DoctorCardsContent(List<DoctorVisitItem> Doctors, DoctorVisitItem? PrimaryDoctor);
public record AIInsightsContent(string Summary, List<string> KeyPoints, string HealthTrend, List<string> Recommendations);
public record QuickStatsContent(int TotalCases, int TotalPrescriptions, int TotalDoctors, int TotalPosts, double HealthScore);
public record HealthTimelineContent(List<TimelineEvent> Events);
public record TimelineEvent(DateTime Date, string Type, string Title, string Description);

// Widget management inputs

public record CreateWidgetInput(
    string PatientId,
    WidgetType Type,
    string? Title,
    WidgetSize Size = WidgetSize.Medium,
    int Row = 0,
    int Column = 0,
    string? CustomConfig = null
);

public record UpdateWidgetInput(
    string WidgetId,
    string? Title,
    WidgetSize? Size,
    int? Row,
    int? Column,
    bool? IsVisible,
    string? CustomConfig
);

public record ReorderWidgetsInput(
    string PatientId,
    List<WidgetPosition> Positions
);

public record WidgetPosition(string WidgetId, int Row, int Column);

// Widget management payloads

public record CreateWidgetPayload(ProfileWidget Widget, string Message);
public record UpdateWidgetPayload(ProfileWidget Widget, string Message);
public record DeleteWidgetPayload(bool Success, string Message);
public record ReorderWidgetsPayload(List<ProfileWidget> Widgets, string Message);

// AI Widget Recommendation

public record WidgetRecommendationPayload(
    List<RecommendedWidget> Recommendations,
    string Reasoning,
    string Message
);

public record RecommendedWidget(
    WidgetType Type,
    string Title,
    string Description,
    WidgetSize SuggestedSize,
    int Priority  // 1-10, higher is more important
);

