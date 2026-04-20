public class Patient
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public int Age { get; set; }

    public string Gender { get; set; }

    public string Phone { get; set; }

    // Navigation
    public User User { get; set; }
    public ICollection<Appointment> Appointments { get; set; }
}