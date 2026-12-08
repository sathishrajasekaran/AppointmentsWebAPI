
using AppointmentBooking.Application.Interfaces;
using AppointmentBooking.Domain.Entities;
using AppointmentBooking.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AppointmentBooking.Infrastructure.Repositories
{
    public class InMemoryAppointmentRepository : IAppointmentRepository
    {
        //private readonly List<Appointment> _appointments = new();
        private readonly AppDBContext _context;
        public InMemoryAppointmentRepository(AppDBContext context)
        {
            _context = context;
        }
        
        public async Task<List<Appointment>> GetAllAsync()
        {
            return await _context.Appointments
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Appointment> GetAppointmentByIdAsync(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("Invalid appointment ID.");
            }
            else
            {
                var appointment = await _context.Appointments
                    .AsNoTracking()
                    .FirstOrDefaultAsync(a => a.Id == id);

                if (appointment == null)
                {
                    throw new KeyNotFoundException("Appointment not found.");
                }

                return appointment;
            }
            
        }

       public async Task<Appointment> AddAsync(Appointment appointment)
        {
            _context.Appointments.Add(appointment);

            await _context.SaveChangesAsync();

            return appointment;
        }

        public async Task<Appointment?> UpdateAppointmentAsync(
            int id,
            Appointment appointment)
        {
            if (id <= 0)
            {
                throw new ArgumentException("Invalid appointment ID.");
            }

            var existingAppointment = await _context.Appointments.FindAsync(id);
            if (existingAppointment == null)
            {
                return null;
            }

            existingAppointment.CustomerName = appointment.CustomerName;
            existingAppointment.ServiceName = appointment.ServiceName;
            existingAppointment.AppointmentDate = appointment.AppointmentDate;
            existingAppointment.Status = appointment.Status;

            await _context.SaveChangesAsync();
            return existingAppointment;
        }

        public async Task<bool> DeleteAppointmentAsync(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("Invalid appointment ID.");
            }

            var appointment = await _context.Appointments.FindAsync(id);
            if (appointment == null)
            {
                return false;
            }

            _context.Appointments.Remove(appointment);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
