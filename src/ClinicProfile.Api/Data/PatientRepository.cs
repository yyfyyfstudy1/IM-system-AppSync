using Dapper;
using MySqlConnector;
using ClinicProfile.Api.Graph;

namespace ClinicProfile.Api.Data;

public interface IDbConnectionFactory
{
    MySqlConnection Create();
}

public sealed class MySqlConnectionFactory : IDbConnectionFactory
{
    private readonly string _conn;
    public MySqlConnectionFactory(string conn) => _conn = conn;
    public MySqlConnection Create() => new MySqlConnection(_conn);
}

public class PatientRepository
{
    private readonly IDbConnectionFactory _factory;
    public PatientRepository(IDbConnectionFactory factory) => _factory = factory;

    // Get all related data for a patient profile
    public async Task<(List<CaseItem>, List<PrescriptionItem>, List<DoctorVisitItem>, List<PostItem>)> GetAllAsync(string patientId)
    {
        using var conn = _factory.Create();
        await conn.OpenAsync();

        var cases = (await conn.QueryAsync<CaseRow>(@"SELECT Id,Hospital,`Date`,Summary,PatientId FROM Cases WHERE PatientId=@pid ORDER BY `Date` DESC LIMIT 5", new { pid = patientId }))
            .Select(x => new CaseItem(x.Id, x.Hospital, x.Date, x.Summary)).ToList();

        var prescriptions = (await conn.QueryAsync<PrescriptionRow>(@"SELECT Id,Drug,Dosage,IssuedAt,PatientId FROM Prescriptions WHERE PatientId=@pid ORDER BY IssuedAt DESC LIMIT 5", new { pid = patientId }))
            .Select(x => new PrescriptionItem(x.Id, x.Drug, x.Dosage, x.IssuedAt)).ToList();

        var doctors = (await conn.QueryAsync<DoctorVisitRow>(@"SELECT DoctorId,DoctorName,Department,LastVisitAt,PatientId FROM DoctorVisits WHERE PatientId=@pid ORDER BY LastVisitAt DESC LIMIT 6", new { pid = patientId }))
            .Select(x => new DoctorVisitItem(x.DoctorId, x.DoctorName, x.Department, x.LastVisitAt)).ToList();

        var posts = (await conn.QueryAsync<PostRow>(@"SELECT Id,Title,Excerpt,PublishedAt,PatientId FROM Posts WHERE PatientId=@pid ORDER BY PublishedAt DESC LIMIT 3", new { pid = patientId }))
            .Select(x => new PostItem(x.Id, x.Title, x.Excerpt, x.PublishedAt)).ToList();

        return (cases, prescriptions, doctors, posts);
    }

    // Get a patient by ID
    public async Task<Patient?> GetPatientByIdAsync(string patientId)
    {
        using var conn = _factory.Create();
        await conn.OpenAsync();

        var row = await conn.QueryFirstOrDefaultAsync<PatientRow>(
            @"SELECT Id, Name, Email, Phone, DateOfBirth, Gender, Address, CreatedAt, UpdatedAt 
              FROM Patients 
              WHERE Id = @pid",
            new { pid = patientId });

        if (row == null) return null;

        return new Patient(
            row.Id,
            row.Name,
            row.Email,
            row.Phone,
            row.DateOfBirth,
            row.Gender,
            row.Address,
            row.CreatedAt,
            row.UpdatedAt
        );
    }

    // Get all patients
    public async Task<List<Patient>> GetAllPatientsAsync()
    {
        using var conn = _factory.Create();
        await conn.OpenAsync();

        var rows = await conn.QueryAsync<PatientRow>(
            @"SELECT Id, Name, Email, Phone, DateOfBirth, Gender, Address, CreatedAt, UpdatedAt 
              FROM Patients 
              ORDER BY CreatedAt DESC");

        return rows.Select(row => new Patient(
            row.Id,
            row.Name,
            row.Email,
            row.Phone,
            row.DateOfBirth,
            row.Gender,
            row.Address,
            row.CreatedAt,
            row.UpdatedAt
        )).ToList();
    }

    // Create a new patient
    public async Task<Patient> CreatePatientAsync(CreatePatientInput input)
    {
        using var conn = _factory.Create();
        await conn.OpenAsync();

        // Generate a new patient ID
        var patientId = $"p-{Guid.NewGuid().ToString("N").Substring(0, 8)}";
        var now = DateTime.UtcNow;

        await conn.ExecuteAsync(
            @"INSERT INTO Patients (Id, Name, Email, Phone, DateOfBirth, Gender, Address, CreatedAt, UpdatedAt)
              VALUES (@Id, @Name, @Email, @Phone, @DateOfBirth, @Gender, @Address, @CreatedAt, @UpdatedAt)",
            new
            {
                Id = patientId,
                Name = input.Name,
                Email = input.Email,
                Phone = input.Phone,
                DateOfBirth = input.DateOfBirth,
                Gender = input.Gender,
                Address = input.Address,
                CreatedAt = now,
                UpdatedAt = now
            });

        return new Patient(
            patientId,
            input.Name,
            input.Email,
            input.Phone,
            input.DateOfBirth,
            input.Gender,
            input.Address,
            now,
            now
        );
    }

    // Update an existing patient
    public async Task<Patient?> UpdatePatientAsync(UpdatePatientInput input)
    {
        using var conn = _factory.Create();
        await conn.OpenAsync();

        // Check if patient exists
        var existing = await GetPatientByIdAsync(input.Id);
        if (existing == null) return null;

        var now = DateTime.UtcNow;

        await conn.ExecuteAsync(
            @"UPDATE Patients 
              SET Name = COALESCE(@Name, Name),
                  Email = COALESCE(@Email, Email),
                  Phone = COALESCE(@Phone, Phone),
                  DateOfBirth = COALESCE(@DateOfBirth, DateOfBirth),
                  Gender = COALESCE(@Gender, Gender),
                  Address = COALESCE(@Address, Address),
                  UpdatedAt = @UpdatedAt
              WHERE Id = @Id",
            new
            {
                Id = input.Id,
                Name = input.Name,
                Email = input.Email,
                Phone = input.Phone,
                DateOfBirth = input.DateOfBirth,
                Gender = input.Gender,
                Address = input.Address,
                UpdatedAt = now
            });

        // Fetch and return updated patient
        return await GetPatientByIdAsync(input.Id);
    }

    // Delete a patient
    public async Task<bool> DeletePatientAsync(string patientId)
    {
        using var conn = _factory.Create();
        await conn.OpenAsync();

        // Check if patient exists
        var existing = await GetPatientByIdAsync(patientId);
        if (existing == null) return false;

        // Note: In a production system, you might want to:
        // 1. Soft delete instead of hard delete
        // 2. Delete or reassign related records (Cases, Prescriptions, etc.)
        // 3. Use transactions for data integrity
        var rowsAffected = await conn.ExecuteAsync(
            "DELETE FROM Patients WHERE Id = @pid",
            new { pid = patientId });

        return rowsAffected > 0;
    }
}
