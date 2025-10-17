using Dapper;
using ClinicProfile.Api.Graph;

namespace ClinicProfile.Api.Data;

public class WidgetRepository
{
    private readonly IDbConnectionFactory _factory;
    
    public WidgetRepository(IDbConnectionFactory factory) => _factory = factory;

    // Get all widgets for a patient
    public async Task<List<WidgetRow>> GetWidgetsByPatientIdAsync(string patientId)
    {
        using var conn = _factory.Create();
        await conn.OpenAsync();

        var rows = await conn.QueryAsync<WidgetRow>(
            @"SELECT Id, PatientId, Type, Title, Size, RowPosition, ColumnPosition, 
                     IsVisible, CustomConfig, CreatedAt, UpdatedAt 
              FROM ProfileWidgets 
              WHERE PatientId = @pid AND IsVisible = TRUE
              ORDER BY RowPosition, ColumnPosition",
            new { pid = patientId });

        return rows.ToList();
    }

    // Get a single widget by ID
    public async Task<WidgetRow?> GetWidgetByIdAsync(string widgetId)
    {
        using var conn = _factory.Create();
        await conn.OpenAsync();

        return await conn.QueryFirstOrDefaultAsync<WidgetRow>(
            @"SELECT Id, PatientId, Type, Title, Size, RowPosition, ColumnPosition, 
                     IsVisible, CustomConfig, CreatedAt, UpdatedAt 
              FROM ProfileWidgets 
              WHERE Id = @wid",
            new { wid = widgetId });
    }

    // Create a new widget
    public async Task<WidgetRow> CreateWidgetAsync(CreateWidgetInput input)
    {
        using var conn = _factory.Create();
        await conn.OpenAsync();

        var widgetId = $"w-{Guid.NewGuid().ToString("N").Substring(0, 8)}";
        var now = DateTime.UtcNow;
        var title = input.Title ?? GetDefaultTitle(input.Type);

        await conn.ExecuteAsync(
            @"INSERT INTO ProfileWidgets (Id, PatientId, Type, Title, Size, RowPosition, 
                                          ColumnPosition, IsVisible, CustomConfig, CreatedAt, UpdatedAt)
              VALUES (@Id, @PatientId, @Type, @Title, @Size, @Row, @Column, @IsVisible, 
                      @CustomConfig, @CreatedAt, @UpdatedAt)",
            new
            {
                Id = widgetId,
                PatientId = input.PatientId,
                Type = input.Type.ToString(),
                Title = title,
                Size = input.Size.ToString(),
                Row = input.Row,
                Column = input.Column,
                IsVisible = true,
                CustomConfig = input.CustomConfig,
                CreatedAt = now,
                UpdatedAt = now
            });

        return new WidgetRow
        {
            Id = widgetId,
            PatientId = input.PatientId,
            Type = input.Type.ToString(),
            Title = title,
            Size = input.Size.ToString(),
            RowPosition = input.Row,
            ColumnPosition = input.Column,
            IsVisible = true,
            CustomConfig = input.CustomConfig,
            CreatedAt = now,
            UpdatedAt = now
        };
    }

    // Update a widget
    public async Task<WidgetRow?> UpdateWidgetAsync(UpdateWidgetInput input)
    {
        using var conn = _factory.Create();
        await conn.OpenAsync();

        var existing = await GetWidgetByIdAsync(input.WidgetId);
        if (existing == null) return null;

        var now = DateTime.UtcNow;

        await conn.ExecuteAsync(
            @"UPDATE ProfileWidgets 
              SET Title = COALESCE(@Title, Title),
                  Size = COALESCE(@Size, Size),
                  RowPosition = COALESCE(@Row, RowPosition),
                  ColumnPosition = COALESCE(@Column, ColumnPosition),
                  IsVisible = COALESCE(@IsVisible, IsVisible),
                  CustomConfig = COALESCE(@CustomConfig, CustomConfig),
                  UpdatedAt = @UpdatedAt
              WHERE Id = @Id",
            new
            {
                Id = input.WidgetId,
                Title = input.Title,
                Size = input.Size?.ToString(),
                Row = input.Row,
                Column = input.Column,
                IsVisible = input.IsVisible,
                CustomConfig = input.CustomConfig,
                UpdatedAt = now
            });

        return await GetWidgetByIdAsync(input.WidgetId);
    }

    // Delete a widget
    public async Task<bool> DeleteWidgetAsync(string widgetId)
    {
        using var conn = _factory.Create();
        await conn.OpenAsync();

        var rowsAffected = await conn.ExecuteAsync(
            "DELETE FROM ProfileWidgets WHERE Id = @wid",
            new { wid = widgetId });

        return rowsAffected > 0;
    }

    // Reorder widgets
    public async Task<bool> ReorderWidgetsAsync(ReorderWidgetsInput input)
    {
        using var conn = _factory.Create();
        await conn.OpenAsync();

        var now = DateTime.UtcNow;

        foreach (var position in input.Positions)
        {
            await conn.ExecuteAsync(
                @"UPDATE ProfileWidgets 
                  SET RowPosition = @Row, 
                      ColumnPosition = @Column, 
                      UpdatedAt = @UpdatedAt
                  WHERE Id = @Id",
                new
                {
                    Id = position.WidgetId,
                    Row = position.Row,
                    Column = position.Column,
                    UpdatedAt = now
                });
        }

        return true;
    }

    // Helper method to get default titles
    private string GetDefaultTitle(WidgetType type) => type switch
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
}

