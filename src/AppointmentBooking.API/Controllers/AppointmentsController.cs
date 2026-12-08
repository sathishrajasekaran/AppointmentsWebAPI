
using AppointmentBooking.Application.DTOs;
using AppointmentBooking.Application.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace AppointmentBooking.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AppointmentsController : ControllerBase
    {
        private readonly AppointmentService _appointmentService;
        private readonly ILogger<AppointmentsController> _logger;

        public AppointmentsController(
            AppointmentService appointmentService,
            ILogger<AppointmentsController> logger)
        {
            _appointmentService = appointmentService;
            _logger = logger;
        }

        // GET: api/Appointments
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            _logger.LogInformation("Request For Retrieve All Appointments");
           
            var appointments =
                await _appointmentService.GetAllAppointmentsAsync();

             _logger.LogInformation($"Retrieved {appointments.Count} appointments");
            
            return Ok(appointments);
        }
        // GET: api/Appointments/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                 _logger.LogInformation("Searching for appointment with ID: {id}", id);
                var appointment =
                    await _appointmentService.GetAppointmentByIdAsync(id);
               
                if (appointment == null)
                {
                    _logger.LogInformation(
                        "Appointment not found. ID: {AppointmentId}", id);

                    return NotFound(new
                    {
                        message = "Appointment not found."
                    });
                }

                return Ok(appointment);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
        // POST: api/Appointments
        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] CreateAppointmentRequest request)
        {
            try
            {
                var appointment =
                    await _appointmentService.CreateAppointmentAsync(request);

                return Ok(appointment);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] UpdateAppointmentRequest request)
        {
            try
            {
                var appointment = await _appointmentService.UpdateAppointmentAsync(id, request);

                if (appointment == null)
                {
                    return NotFound();
                }

                return Ok(appointment);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var appointment = await _appointmentService.DeleteAppointmentByIdAsync(id);
            // Implementation for deleting an appointment
            return Ok();
        }
    }
}
