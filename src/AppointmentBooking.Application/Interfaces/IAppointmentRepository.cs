namespace AppointmentBooking.Application.Interfaces;
using AppointmentBooking.Domain.Entities;
public interface IAppointmentRepository
{
    Task<List<Appointment>> GetAllAsync();
    Task<Appointment> AddAsync(Appointment appointment);
    Task<Appointment> GetAppointmentByIdAsync(int id);
    Task<Appointment?> UpdateAppointmentAsync(int id, Appointment appointment);
    Task<bool> DeleteAppointmentAsync(int id);
}
