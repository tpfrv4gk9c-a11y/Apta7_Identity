namespace Apta5_Identity.Models
{
    public class StudentListViewModel
    {
        public IEnumerable<Student> Students { get; set; } = Enumerable.Empty<Student>();
        public int PageNumber { get; set; }
        public int TotalPages { get; set; }
        public string SearchString { get; set; } = string.Empty;
    }
}
