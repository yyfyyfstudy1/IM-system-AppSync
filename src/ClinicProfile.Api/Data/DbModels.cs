namespace ClinicProfile.Api.Data;

// Database row models for mapping query results

internal class PatientRow 
{ 
    public string Id { get; set; } = default!; 
    public string Name { get; set; } = default!; 
    public string? Email { get; set; } 
    public string? Phone { get; set; } 
    public DateTime? DateOfBirth { get; set; } 
    public string? Gender { get; set; } 
    public string? Address { get; set; } 
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

internal class CaseRow { public string Id { get; set; } = default!; public string Hospital { get; set; } = default!; public DateTime? Date { get; set; } public string? Summary { get; set; } public string PatientId { get; set; } = default!; }
internal class PrescriptionRow { public string Id { get; set; } = default!; public string Drug { get; set; } = default!; public string Dosage { get; set; } = default!; public DateTime? IssuedAt { get; set; } public string PatientId { get; set; } = default!; }
internal class DoctorVisitRow { public string DoctorId { get; set; } = default!; public string DoctorName { get; set; } = default!; public string Department { get; set; } = default!; public DateTime? LastVisitAt { get; set; } public string PatientId { get; set; } = default!; }
internal class PostRow { public string Id { get; set; } = default!; public string Title { get; set; } = default!; public string? Excerpt { get; set; } public DateTime? PublishedAt { get; set; } public string PatientId { get; set; } = default!; }

internal class WidgetRow
{
    public string Id { get; set; } = default!;
    public string PatientId { get; set; } = default!;
    public string Type { get; set; } = default!;
    public string Title { get; set; } = default!;
    public string Size { get; set; } = default!;
    public int RowPosition { get; set; }
    public int ColumnPosition { get; set; }
    public bool IsVisible { get; set; }
    public string? CustomConfig { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

