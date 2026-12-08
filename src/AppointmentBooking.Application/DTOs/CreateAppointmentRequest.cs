using System.ComponentModel.DataAnnotations;

namespace AppointmentBooking.Application.DTOs;
public class CreateAppointmentRequest
    {
        [Required]
        [StringLength(100)]
        public string CustomerName { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string ServiceName { get; set; } = string.Empty;

        [Required]
        public DateTime AppointmentDate { get; set; }
    }
