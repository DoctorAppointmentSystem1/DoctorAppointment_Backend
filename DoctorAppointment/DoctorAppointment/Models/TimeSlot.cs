public class TimeSlot
{
    public int Id { get; set; }

    public int DoctorId { get; set; }

    public DateTime StartTime { get; set; }

    public DateTime EndTime { get; set; }

    public bool IsBooked { get; set; }

    // Concurrency (important)
    public byte[] RowVersion { get; set; }

    // Navigation
    public Doctor Doctor { get; set; }
}