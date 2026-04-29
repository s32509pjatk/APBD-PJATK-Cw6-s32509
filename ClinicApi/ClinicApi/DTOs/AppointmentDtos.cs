using System.ComponentModel.DataAnnotations;

namespace ClinicApi.DTOs;

public class CreateAppointmentRequestDto
{
    [Required]
    public int IdPatient { get; set; }

    [Required]
    public int IdDoctor { get; set; }

    [Required]
    public DateTime AppointmentDate { get; set; }

    [Required]
    [MaxLength(250)] // NVARCHAR(250) w tabeli Appointments
    public string Reason { get; set; } = string.Empty;
}

public class UpdateAppointmentRequestDto
{
    [Required]
    public int IdPatient { get; set; }

    [Required]
    public int IdDoctor { get; set; }

    [Required]
    public DateTime AppointmentDate { get; set; }

    [Required]
    [MaxLength(30)] 
    [RegularExpression("^(Scheduled|Completed|Cancelled)$", ErrorMessage = "Nieprawidłowy status.")]
    public string Status { get; set; } = string.Empty;

    [Required]
    [MaxLength(250)] 
    public string Reason { get; set; } = string.Empty;

    [MaxLength(500)] 
    public string? InternalNotes { get; set; }
}
public class AppointmentListDto
{
    public int IdAppointment { get; set; }
    public DateTime AppointmentDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public string Reason { get; set; } = string.Empty;
    public string PatientFullName { get; set; } = string.Empty;
    public string PatientEmail { get; set; } = string.Empty;
}
public class AppointmentDetailsDto
{
    public int IdAppointment { get; set; }
    public DateTime AppointmentDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public string Reason { get; set; } = string.Empty;
    public string? InternalNotes { get; set; }
    public DateTime CreatedAt { get; set; }

    [MaxLength(161)] 
    public string PatientFullName { get; set; } = string.Empty;

    [EmailAddress]
    [MaxLength(120)] 
    public string PatientEmail { get; set; } = string.Empty;

    [MaxLength(30)] 
    public string PatientPhone { get; set; } = string.Empty;

    [MaxLength(161)] 
    public string DoctorFullName { get; set; } = string.Empty;

    [MaxLength(40)] 
    public string DoctorLicenseNumber { get; set; } = string.Empty;

    [MaxLength(100)] 
    public string Specialization { get; set; } = string.Empty;
}
public class ErrorResponseDto
{
    public string Message { get; set; } = string.Empty;
}