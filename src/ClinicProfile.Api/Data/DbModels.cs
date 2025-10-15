namespace ClinicProfile.Api.Data;

internal class CaseRow { public string Id { get; set; } = default!; public string Hospital { get; set; } = default!; public DateTime? Date { get; set; } public string? Summary { get; set; } public string PatientId { get; set; } = default!; }
internal class PrescriptionRow { public string Id { get; set; } = default!; public string Drug { get; set; } = default!; public string Dosage { get; set; } = default!; public DateTime? IssuedAt { get; set; } public string PatientId { get; set; } = default!; }
internal class DoctorVisitRow { public string DoctorId { get; set; } = default!; public string DoctorName { get; set; } = default!; public string Department { get; set; } = default!; public DateTime? LastVisitAt { get; set; } public string PatientId { get; set; } = default!; }
internal class PostRow { public string Id { get; set; } = default!; public string Title { get; set; } = default!; public string? Excerpt { get; set; } public DateTime? PublishedAt { get; set; } public string PatientId { get; set; } = default!; }

