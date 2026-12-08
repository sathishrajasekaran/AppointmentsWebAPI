using System.ComponentModel.DataAnnotations;

namespace AppointmentBooking.Application.DTOs;
public class UpdateAppointmentRequest
    {
        [Required]
        [StringLength(100)]
        public string CustomerName { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string ServiceName { get; set; } = string.Empty;

        [Required]
        public DateTime AppointmentDate { get; set; }

        [StringLength(100)]
        public string Status { get; set; } = string.Empty;
}
    
