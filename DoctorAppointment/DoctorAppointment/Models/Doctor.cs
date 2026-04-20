public class Doctor
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public int SpecialityId { get; set; }

    public int ExperienceYears { get; set; }

    public decimal ConsultationFee { get; set; }

    public Mode Mode { get; set; }

    public string? ClinicAddress { get; set; }   // Offline

    public string? VideoLink { get; set; }       // Online

    // Navigation
    public User User { get; set; }
    public Speciality Speciality { get; set; }
    public ICollection<TimeSlot> TimeSlots { get; set; }
    public ICollection<Appointment> Appointments { get; set; }
}