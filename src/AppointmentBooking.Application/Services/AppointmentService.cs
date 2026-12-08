using AppointmentBooking.Application.Interfaces;
using AppointmentBooking.Application.DTOs;
using AppointmentBooking.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace AppointmentBooking.Application.Services
{
    public class AppointmentService
    {
        private readonly IAppointmentRepository _repository;
        private readonly ILogger<AppointmentService> _logger;

        public AppointmentService(IAppointmentRepository repository, ILogger<AppointmentService> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task<List<AppointmentResponse>> GetAllAppointmentsAsync()
        {
            var appointments = await _repository.GetAllAsync();
            _logger.LogInformation("Retrieved All appointments from the repository");
            return appointments.Select(a => new AppointmentResponse
            {
                Id = a.Id,
                CustomerName = a.CustomerName,
                ServiceName = a.ServiceName,
                AppointmentDate = a.AppointmentDate,
                Status = a.Status
            }).ToList();
        }

        public async Task<AppointmentResponse?> GetAppointmentByIdAsync(int id)
        {
            var appointment = await _repository.GetAppointmentByIdAsync(id);

            if (appointment == null)
            {
                _logger.LogWarning("Appointment not found");
                return null;
            }

            _logger.LogInformation("Appointment retrieved successfully");
            return new AppointmentResponse
            {
                Id = appointment.Id,
                CustomerName = appointment.CustomerName,
                ServiceName = appointment.ServiceName,
                AppointmentDate = appointment.AppointmentDate,
                Status = appointment.Status
            };
        }

        public async Task<AppointmentResponse> CreateAppointmentAsync(
            CreateAppointmentRequest request)
        {
            if (request.AppointmentDate <= DateTime.Now)
            {
                throw new ArgumentException(
                    "Appointment date must be in the future.");
            }

            var appointment = new Appointment
            {
                CustomerName = request.CustomerName,
                ServiceName = request.ServiceName,
                AppointmentDate = request.AppointmentDate,
                Status = "Pending"
            };

            var createdAppointment = await _repository.AddAsync(appointment);

            _logger.LogInformation(
                "Appointment {createdAppointment.Id} created for {createdAppointment.CustomerName}",
                createdAppointment.Id,
                createdAppointment.CustomerName);
            return new AppointmentResponse
            {
                Id = createdAppointment.Id,
                CustomerName = createdAppointment.CustomerName,
                ServiceName = createdAppointment.ServiceName,
                AppointmentDate = createdAppointment.AppointmentDate,
                Status = createdAppointment.Status
            };
        }

        public async Task<AppointmentResponse?> UpdateAppointmentAsync(
            int id,
            UpdateAppointmentRequest request)
        {
            if (request.AppointmentDate <= DateTime.Now)
            {
                throw new ArgumentException(
                    "Appointment date must be in the future.");
            }

            var appointment = new Appointment
            {
                CustomerName = request.CustomerName,
                ServiceName = request.ServiceName,
                AppointmentDate = request.AppointmentDate,
                Status = request.Status
            };

            var updatedAppointment =
                await _repository.UpdateAppointmentAsync(id, appointment);

            if (updatedAppointment == null)
            {
                _logger.LogWarning("Appointment not found");
                return null;
            }

            _logger.LogInformation("Appointment updated successfully");
            return new AppointmentResponse
            {
                Id = updatedAppointment.Id,
                CustomerName = updatedAppointment.CustomerName,
                ServiceName = updatedAppointment.ServiceName,
                AppointmentDate = updatedAppointment.AppointmentDate,
                Status = updatedAppointment.Status
            };
        }

        public async Task<bool> DeleteAppointmentByIdAsync(int id)
        {
            return await _repository.DeleteAppointmentAsync(id);
        }
    }
}
