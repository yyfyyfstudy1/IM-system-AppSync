namespace ClinicProfile.Api.Graph;

public record PatientProfile(
    string PatientId,
    IReadOnlyList<CaseItem> Cases,
    IReadOnlyList<PrescriptionItem> Prescriptions,
    IReadOnlyList<DoctorVisitItem> VisitedDoctors,
    IReadOnlyList<PostItem> Posts,
    DateTime UpdatedAt
);

public record CaseItem(string Id, string Hospital, DateTime? Date, string? Summary);
public record PrescriptionItem(string Id, string Drug, string Dosage, DateTime? IssuedAt);
public record DoctorVisitItem(string DoctorId, string DoctorName, string Department, DateTime? LastVisitAt);
public record PostItem(string Id, string Title, string? Excerpt, DateTime? PublishedAt);

