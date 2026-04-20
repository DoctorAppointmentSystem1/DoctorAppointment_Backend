using System.Numerics;

public class User
{
    public int Id { get; set; }

    public string Name { get; set; }

    public string Email { get; set; }

    public string PasswordHash { get; set; }

    public Role Role { get; set; }

    public DateTime CreatedAt { get; set; }

    // Navigation
    public Patient Patient { get; set; }
    public Doctor Doctor { get; set; }
}