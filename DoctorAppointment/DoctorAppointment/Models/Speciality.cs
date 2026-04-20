public class Speciality
{
    public int Id { get; set; }

    public string Name { get; set; }

    // Navigation
    public ICollection<Doctor> Doctors { get; set; }
}