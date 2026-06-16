namespace StudentManagement.Models
{
    public class StudentListViewModel
    {
        public List<Student> Students { get; set; } = new();
        public string? Search { get; set; }
        public int Page { get; set; } = 1;
        public int TotalPages { get; set; }
        public int TotalCount { get; set; }
        public string SortOrder { get; set; } = "name_asc";
        public int PageSize { get; set; } = 5;
    }
}
