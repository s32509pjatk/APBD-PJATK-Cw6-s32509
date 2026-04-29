using Microsoft.AspNetCore.Mvc;
using ClinicApi.DTOs;
using ClinicApi.Repositories;

namespace ClinicApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AppointmentsController : ControllerBase
{
    private readonly IAppointmentsRepository _repo;

    public AppointmentsController(IAppointmentsRepository repo) => _repo = repo;

    [HttpGet]
    public async Task<IActionResult> GetAll(string? status, string? patientLastName)
    {
        return Ok(await _repo.GetAppointmentsAsync(status, patientLastName));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var res = await _repo.GetAppointmentByIdAsync(id);
        return res == null ? NotFound() : Ok(res);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateAppointmentRequestDto request)
    {
        if (request.AppointmentDate <= DateTime.Now)
            return BadRequest(new ErrorResponseDto { Message = "Data musi być w przyszłości." });

        if (!await _repo.IsEntityActiveAsync("Patients", "IdPatient", request.IdPatient))
            return BadRequest(new ErrorResponseDto { Message = "Pacjent nieaktywny lub brak." });

        if (!await _repo.IsEntityActiveAsync("Doctors", "IdDoctor", request.IdDoctor))
            return BadRequest(new ErrorResponseDto { Message = "Lekarz nieaktywny lub brak." });

        if (!await _repo.IsDoctorAvailableAsync(request.IdDoctor, request.AppointmentDate))
            return Conflict(new ErrorResponseDto { Message = "Lekarz ma już wizytę w tym terminie." });

        var id = await _repo.AddAppointmentAsync(request);
        return CreatedAtAction(nameof(GetById), new { id }, null);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateAppointmentRequestDto request)
    {
        var current = await _repo.GetAppointmentByIdAsync(id);
        if (current == null) return NotFound();

        if (current.Status == "Completed" && current.AppointmentDate != request.AppointmentDate)
            return BadRequest(new ErrorResponseDto { Message = "Nie można zmienić daty zakończonej wizyty." });

        if (!await _repo.IsDoctorAvailableAsync(request.IdDoctor, request.AppointmentDate, id))
            return Conflict(new ErrorResponseDto { Message = "Lekarz ma już wizytę w tym terminie." });

        await _repo.UpdateAppointmentAsync(id, request);
        return Ok();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var status = await _repo.GetStatusAsync(id);
        if (status == null) return NotFound();
        if (status == "Completed") return Conflict(new ErrorResponseDto { Message = "Nie usuwamy zakończonych wizyt." });

        await _repo.DeleteAppointmentAsync(id);
        return NoContent();
    }
}