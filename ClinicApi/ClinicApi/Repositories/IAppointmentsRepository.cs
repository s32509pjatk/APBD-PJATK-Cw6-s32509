using ClinicApi.DTOs;

namespace ClinicApi.Repositories;

public interface IAppointmentsRepository
{
    Task<IEnumerable<AppointmentListDto>> GetAppointmentsAsync(string? status, string? patientLastName);
    Task<AppointmentDetailsDto?> GetAppointmentByIdAsync(int id);
    Task<int> AddAppointmentAsync(CreateAppointmentRequestDto request);
    Task<bool> UpdateAppointmentAsync(int id, UpdateAppointmentRequestDto request);
    Task<bool> DeleteAppointmentAsync(int id);
    Task<bool> IsDoctorAvailableAsync(int doctorId, DateTime date, int? excludeId = null);
    Task<bool> IsEntityActiveAsync(string table, string idColumn, int id);
    Task<string?> GetStatusAsync(int id);
}