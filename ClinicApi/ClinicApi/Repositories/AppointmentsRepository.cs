using Microsoft.Data.SqlClient;
using ClinicApi.DTOs;


namespace ClinicApi.Repositories;

public class AppointmentsRepository : IAppointmentsRepository
{
    private readonly string _connString;

    public AppointmentsRepository(IConfiguration config)
    {
        _connString = config.GetConnectionString("DefaultConnection")!;
    }

    public async Task<IEnumerable<AppointmentListDto>> GetAppointmentsAsync(string? status, string? patientLastName)
    {
        var result = new List<AppointmentListDto>();
        await using var conn = new SqlConnection(_connString);
        await using var cmd = new SqlCommand("""
            SELECT a.IdAppointment, a.AppointmentDate, a.Status, a.Reason, 
                   p.FirstName + ' ' + p.LastName, p.Email
            FROM Appointments a JOIN Patients p ON a.IdPatient = p.IdPatient
            WHERE (@Status IS NULL OR a.Status = @Status)
              AND (@LastName IS NULL OR p.LastName = @LastName)
            ORDER BY a.AppointmentDate
            """, conn);

        cmd.Parameters.AddWithValue("@Status", (object?)status ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@LastName", (object?)patientLastName ?? DBNull.Value);

        await conn.OpenAsync();
        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            result.Add(new AppointmentListDto {
                IdAppointment = reader.GetInt32(0),
                AppointmentDate = reader.GetDateTime(1),
                Status = reader.GetString(2),
                Reason = reader.GetString(3),
                PatientFullName = reader.GetString(4),
                PatientEmail = reader.GetString(5)
            });
        }
        return result;
    }

    public async Task<AppointmentDetailsDto?> GetAppointmentByIdAsync(int id)
    {
        await using var conn = new SqlConnection(_connString);
        await using var cmd = new SqlCommand("""
            SELECT a.IdAppointment, a.AppointmentDate, a.Status, a.Reason, a.InternalNotes, a.CreatedAt,
                   p.FirstName + ' ' + p.LastName, p.Email, p.PhoneNumber,
                   d.FirstName + ' ' + d.LastName, d.LicenseNumber, s.Name
            FROM Appointments a
            JOIN Patients p ON a.IdPatient = p.IdPatient
            JOIN Doctors d ON a.IdDoctor = d.IdDoctor
            JOIN Specializations s ON d.IdSpecialization = s.IdSpecialization
            WHERE a.IdAppointment = @Id
            """, conn);
        cmd.Parameters.AddWithValue("@Id", id);

        await conn.OpenAsync();
        await using var reader = await cmd.ExecuteReaderAsync();
        if (!await reader.ReadAsync()) return null;

        return new AppointmentDetailsDto {
            IdAppointment = reader.GetInt32(0),
            AppointmentDate = reader.GetDateTime(1),
            Status = reader.GetString(2),
            Reason = reader.GetString(3),
            InternalNotes = reader.IsDBNull(4) ? null : reader.GetString(4),
            CreatedAt = reader.GetDateTime(5),
            PatientFullName = reader.GetString(6),
            PatientEmail = reader.GetString(7),
            PatientPhone = reader.GetString(8),
            DoctorFullName = reader.GetString(9),
            DoctorLicenseNumber = reader.GetString(10),
            Specialization = reader.GetString(11)
        };
    }

    public async Task<int> AddAppointmentAsync(CreateAppointmentRequestDto request)
    {
        await using var conn = new SqlConnection(_connString);
        await using var cmd = new SqlCommand("""
            INSERT INTO Appointments (IdPatient, IdDoctor, AppointmentDate, Status, Reason)
            OUTPUT INSERTED.IdAppointment
            VALUES (@P, @D, @Date, 'Scheduled', @Reason)
            """, conn);
        cmd.Parameters.AddWithValue("@P", request.IdPatient);
        cmd.Parameters.AddWithValue("@D", request.IdDoctor);
        cmd.Parameters.AddWithValue("@Date", request.AppointmentDate);
        cmd.Parameters.AddWithValue("@Reason", request.Reason);

        await conn.OpenAsync();
        return (int)(await cmd.ExecuteScalarAsync() ?? 0);
    }

    public async Task<bool> UpdateAppointmentAsync(int id, UpdateAppointmentRequestDto request)
    {
        await using var conn = new SqlConnection(_connString);
        await using var cmd = new SqlCommand("""
            UPDATE Appointments SET IdPatient = @P, IdDoctor = @D, AppointmentDate = @Date,
                                    Status = @S, Reason = @R, InternalNotes = @N
            WHERE IdAppointment = @Id
            """, conn);
        cmd.Parameters.AddWithValue("@Id", id);
        cmd.Parameters.AddWithValue("@P", request.IdPatient);
        cmd.Parameters.AddWithValue("@D", request.IdDoctor);
        cmd.Parameters.AddWithValue("@Date", request.AppointmentDate);
        cmd.Parameters.AddWithValue("@S", request.Status);
        cmd.Parameters.AddWithValue("@R", request.Reason);
        cmd.Parameters.AddWithValue("@N", (object?)request.InternalNotes ?? DBNull.Value);

        await conn.OpenAsync();
        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    public async Task<bool> DeleteAppointmentAsync(int id)
    {
        await using var conn = new SqlConnection(_connString);
        await using var cmd = new SqlCommand("DELETE FROM Appointments WHERE IdAppointment = @Id", conn);
        cmd.Parameters.AddWithValue("@Id", id);
        await conn.OpenAsync();
        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    public async Task<bool> IsDoctorAvailableAsync(int doctorId, DateTime date, int? excludeId = null)
    {
        await using var conn = new SqlConnection(_connString);
        await using var cmd = new SqlCommand("""
            SELECT COUNT(1) FROM Appointments 
            WHERE IdDoctor = @D AND AppointmentDate = @Date AND Status != 'Cancelled'
            AND (@ExcludeId IS NULL OR IdAppointment != @ExcludeId)
            """, conn);
        cmd.Parameters.AddWithValue("@D", doctorId);
        cmd.Parameters.AddWithValue("@Date", date);
        cmd.Parameters.AddWithValue("@ExcludeId", (object?)excludeId ?? DBNull.Value);

        await conn.OpenAsync();
        var count = await cmd.ExecuteScalarAsync();
        return Convert.ToInt32(count) == 0;
    }

    public async Task<bool> IsEntityActiveAsync(string table, string idColumn, int id)
    {
        await using var conn = new SqlConnection(_connString);
        string query = $"""SELECT COUNT(1) FROM {table} WHERE {idColumn} = @Id AND IsActive = 1""";
        await using var cmd = new SqlCommand(query, conn);
        cmd.Parameters.AddWithValue("@Id", id);
        await conn.OpenAsync();
        var result = await cmd.ExecuteScalarAsync();
        return result != null && Convert.ToInt32(result) > 0;
    }

    public async Task<string?> GetStatusAsync(int id)
    {
        await using var conn = new SqlConnection(_connString);
        await using var cmd = new SqlCommand("""SELECT Status FROM Appointments WHERE IdAppointment = @Id", conn""");
        cmd.Parameters.AddWithValue("@Id", id);
        await conn.OpenAsync();
        return (string?)await cmd.ExecuteScalarAsync();
    }
}