using StudentManagement.Models;
using StudentManagement.Repositories;

namespace StudentManagement.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _repo;
        private const int PageSize = 5;

        public StudentService(IStudentRepository repo) => _repo = repo;

        public async Task<StudentListViewModel> GetPagedAsync(string? search, int page, string sortOrder)
        {
            if (page < 1) page = 1;
            var (items, total) = await _repo.GetPagedAsync(search, page, PageSize, sortOrder);
            var totalPages = (int)Math.Ceiling(total / (double)PageSize);
            if (totalPages == 0) totalPages = 1;
            if (page > totalPages) page = totalPages;

            return new StudentListViewModel
            {
                Students = items,
                Search = search,
                Page = page,
                TotalPages = totalPages,
                TotalCount = total,
                SortOrder = sortOrder,
                PageSize = PageSize
            };
        }

        public Task<Student?> GetByIdAsync(int id) => _repo.GetByIdAsync(id);

        public Task CreateAsync(Student student) => _repo.AddAsync(student);

        public Task UpdateAsync(Student student) => _repo.UpdateAsync(student);

        public Task DeleteAsync(int id) => _repo.DeleteAsync(id);
    }
}
