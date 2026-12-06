namespace Apta5_Identity.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Specialty { get; set; } = string.Empty;

        // Осы жаңа жолды қосу керек:
        public string? ProfileImagePath { get; set; }
    }
}