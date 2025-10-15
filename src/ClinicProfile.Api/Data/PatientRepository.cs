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
}
