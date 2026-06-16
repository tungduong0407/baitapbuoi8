using StudentManagement.Models;

namespace StudentManagement.Repositories
{
    public interface IStudentRepository
    {
        Task<(List<Student> Items, int TotalCount)> GetPagedAsync(string? search, int page, int pageSize, string sortOrder);
        Task<Student?> GetByIdAsync(int id);
        Task AddAsync(Student student);
        Task UpdateAsync(Student student);
        Task DeleteAsync(int id);
        Task<int> CountAsync();
    }
}
