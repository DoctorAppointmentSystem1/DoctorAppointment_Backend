public class Appointment
{
    public int Id { get; set; }

    public int PatientId { get; set; }

    public int DoctorId { get; set; }

    public int TimeSlotId { get; set; }

    public Mode Mode { get; set; }

    public AppointmentStatus Status { get; set; }

    public DateTime BookingDate { get; set; }

    // Mode specific
    public string? VideoLink { get; set; }
    public string? ClinicAddress { get; set; }

    // Navigation
    public Patient Patient { get; set; }
    public Doctor Doctor { get; set; }
    public TimeSlot TimeSlot { get; set; }
}