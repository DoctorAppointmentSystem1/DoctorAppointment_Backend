public class AppointmentHistory
{
    public int Id { get; set; }

    public int AppointmentId { get; set; }

    public AppointmentStatus Status { get; set; }

    public DateTime ChangedAt { get; set; }

    // Navigation
    public Appointment Appointment { get; set; }
}