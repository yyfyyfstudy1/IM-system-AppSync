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

