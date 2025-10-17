using ClinicProfile.Api.Data;
using ClinicProfile.Api.Graph;
using OpenAI.Chat;

namespace ClinicProfile.Api.Services;

/// <summary>
/// Service for generating widget content
/// </summary>
public class WidgetContentService
{
    private readonly PatientRepository _patientRepo;
    private readonly ChatClient _chatClient;
    private readonly ILogger<WidgetContentService> _logger;

    public WidgetContentService(
        PatientRepository patientRepo,
        ChatClient chatClient,
        ILogger<WidgetContentService> logger)
    {
        _patientRepo = patientRepo;
        _chatClient = chatClient;
        _logger = logger;
    }

    /// <summary>
    /// Generate content for a specific widget type
    /// </summary>
    public async Task<object> GenerateWidgetContentAsync(string patientId, WidgetType widgetType)
    {
        try
        {
            return widgetType switch
            {
                WidgetType.RecentCases => await GenerateRecentCasesContent(patientId),
                WidgetType.PrescriptionReminder => await GeneratePrescriptionReminderContent(patientId),
                WidgetType.DoctorCards => await GenerateDoctorCardsContent(patientId),
                WidgetType.HealthTimeline => await GenerateHealthTimelineContent(patientId),
                WidgetType.AIInsights => await GenerateAIInsightsContent(patientId),
                WidgetType.QuickStats => await GenerateQuickStatsContent(patientId),
                WidgetType.RecentPosts => await GenerateRecentPostsContent(patientId),
                WidgetType.HealthScore => await GenerateHealthScoreContent(patientId),
                _ => new { Message = "Widget type not supported yet" }
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to generate content for widget type {WidgetType}", widgetType);
            return new { Error = "Failed to generate widget content" };
        }
    }

    private async Task<RecentCasesContent> GenerateRecentCasesContent(string patientId)
    {
        var (cases, _, _, _) = await _patientRepo.GetAllAsync(patientId);
        return new RecentCasesContent(cases, cases.Count);
    }

    private async Task<PrescriptionReminderContent> GeneratePrescriptionReminderContent(string patientId)
    {
        var (_, prescriptions, _, _) = await _patientRepo.GetAllAsync(patientId);
        var expiringCount = prescriptions.Count(p => p.IssuedAt.HasValue && 
                                                      p.IssuedAt.Value > DateTime.UtcNow.AddMonths(-1));
        return new PrescriptionReminderContent(prescriptions, expiringCount);
    }

    private async Task<DoctorCardsContent> GenerateDoctorCardsContent(string patientId)
    {
        var (_, _, doctors, _) = await _patientRepo.GetAllAsync(patientId);
        var primaryDoctor = doctors.OrderByDescending(d => d.LastVisitAt).FirstOrDefault();
        return new DoctorCardsContent(doctors, primaryDoctor);
    }

    private async Task<HealthTimelineContent> GenerateHealthTimelineContent(string patientId)
    {
        var (cases, prescriptions, doctors, _) = await _patientRepo.GetAllAsync(patientId);
        
        var events = new List<TimelineEvent>();

        // Add cases to timeline
        foreach (var c in cases)
        {
            if (c.Date.HasValue)
            {
                events.Add(new TimelineEvent(
                    c.Date.Value,
                    "Case",
                    c.Hospital,
                    c.Summary ?? "Medical case"
                ));
            }
        }

        // Add prescriptions to timeline
        foreach (var p in prescriptions)
        {
            if (p.IssuedAt.HasValue)
            {
                events.Add(new TimelineEvent(
                    p.IssuedAt.Value,
                    "Prescription",
                    p.Drug,
                    $"Dosage: {p.Dosage}"
                ));
            }
        }

        // Add doctor visits to timeline
        foreach (var d in doctors)
        {
            if (d.LastVisitAt.HasValue)
            {
                events.Add(new TimelineEvent(
                    d.LastVisitAt.Value,
                    "Doctor Visit",
                    d.DoctorName,
                    $"Department: {d.Department}"
                ));
            }
        }

        // Sort by date descending
        var sortedEvents = events.OrderByDescending(e => e.Date).ToList();

        return new HealthTimelineContent(sortedEvents);
    }

    private async Task<AIInsightsContent> GenerateAIInsightsContent(string patientId)
    {
        try
        {
            var patient = await _patientRepo.GetPatientByIdAsync(patientId);
            var (cases, prescriptions, doctors, _) = await _patientRepo.GetAllAsync(patientId);

            var prompt = $@"Analyze this patient's health data and provide insights:

Patient: {patient?.Name ?? "Unknown"}
Total Cases: {cases.Count}
Recent Cases: {string.Join(", ", cases.Take(3).Select(c => $"{c.Hospital} - {c.Summary}"))}

Total Prescriptions: {prescriptions.Count}
Recent Prescriptions: {string.Join(", ", prescriptions.Take(3).Select(p => $"{p.Drug} ({p.Dosage})"))}

Doctors Visited: {doctors.Count}
Recent Doctors: {string.Join(", ", doctors.Take(3).Select(d => $"{d.DoctorName} - {d.Department}"))}

Provide:
1. A brief health summary (2-3 sentences)
2. 3 key health points
3. Overall health trend (Improving/Stable/Needs Attention)
4. 3 personalized recommendations

Format as JSON with keys: summary, keyPoints (array), healthTrend (string), recommendations (array)";

            var messages = new List<ChatMessage>
            {
                new SystemChatMessage("You are a healthcare analyst AI. Provide insightful, personalized health analysis. Return only valid JSON."),
                new UserChatMessage(prompt)
            };

            var completion = await _chatClient.CompleteChatAsync(messages);
            var response = completion.Value.Content[0].Text;

            // Parse JSON response
            var insights = System.Text.Json.JsonSerializer.Deserialize<AIInsightsResponse>(response);

            return new AIInsightsContent(
                insights?.summary ?? "Analysis in progress...",
                insights?.keyPoints ?? new List<string> { "Loading insights..." },
                insights?.healthTrend ?? "Stable",
                insights?.recommendations ?? new List<string> { "Continue regular check-ups" }
            );
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to generate AI insights");
            return new AIInsightsContent(
                "AI insights temporarily unavailable",
                new List<string> { "Unable to generate insights at this time" },
                "Unknown",
                new List<string> { "Please try again later" }
            );
        }
    }

    private async Task<QuickStatsContent> GenerateQuickStatsContent(string patientId)
    {
        var (cases, prescriptions, doctors, posts) = await _patientRepo.GetAllAsync(patientId);
        
        // Calculate a simple health score based on activity
        double healthScore = 75.0; // Base score
        
        if (prescriptions.Count > 5) healthScore -= 10;
        if (doctors.Count > 3) healthScore += 5;
        if (cases.Count < 3) healthScore += 10;
        
        healthScore = Math.Max(0, Math.Min(100, healthScore));

        return new QuickStatsContent(
            cases.Count,
            prescriptions.Count,
            doctors.Count,
            posts.Count,
            healthScore
        );
    }

    private async Task<object> GenerateRecentPostsContent(string patientId)
    {
        var (_, _, _, posts) = await _patientRepo.GetAllAsync(patientId);
        return new { Posts = posts, TotalCount = posts.Count };
    }

    private async Task<object> GenerateHealthScoreContent(string patientId)
    {
        var stats = await GenerateQuickStatsContent(patientId);
        return new
        {
            Score = stats.HealthScore,
            Grade = stats.HealthScore switch
            {
                >= 90 => "Excellent",
                >= 75 => "Good",
                >= 60 => "Fair",
                _ => "Needs Attention"
            },
            LastUpdated = DateTime.UtcNow
        };
    }

    // Helper class for JSON deserialization
    private class AIInsightsResponse
    {
        public string summary { get; set; } = string.Empty;
        public List<string> keyPoints { get; set; } = new();
        public string healthTrend { get; set; } = string.Empty;
        public List<string> recommendations { get; set; } = new();
    }
}

