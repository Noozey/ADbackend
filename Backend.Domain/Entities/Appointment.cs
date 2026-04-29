using System.ComponentModel.DataAnnotations;

namespace Backend.Domain.Entities;

public class Appointment
{
    [Key]
    public int AppointmentId { get; set; }
    public int CustomerId { get; set; }
    public Customer? Customer { get; set; }
    public DateTime AppointmentDate { get; set; }
    public string? Description { get; set; }
    public string Status { get; set; } = "Pending";
}
