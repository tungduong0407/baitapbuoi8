using Microsoft.EntityFrameworkCore;
using StudentManagement.Data;
using StudentManagement.Models;

namespace StudentManagement.Repositories
{
    public class StudentRepository : IStudentRepository
    {
        private readonly ApplicationDbContext _db;

        public StudentRepository(ApplicationDbContext db) => _db = db;

        public async Task<(List<Student> Items, int TotalCount)> GetPagedAsync(string? search, int page, int pageSize, string sortOrder)
        {
            var query = _db.Students.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLower();
                query = query.Where(s =>
                    s.Name.ToLower().Contains(term) ||
                    s.Email.ToLower().Contains(term));
            }

            query = sortOrder switch
            {
                "name_desc" => query.OrderByDescending(s => s.Name),
                "email_asc" => query.OrderBy(s => s.Email),
                "email_desc" => query.OrderByDescending(s => s.Email),
                "age_asc" => query.OrderBy(s => s.Age),
                "age_desc" => query.OrderByDescending(s => s.Age),
                _ => query.OrderBy(s => s.Name)
            };

            var total = await query.CountAsync();
            var items = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, total);
        }

        public Task<Student?> GetByIdAsync(int id) =>
            _db.Students.FirstOrDefaultAsync(s => s.Id == id);

        public async Task AddAsync(Student student)
        {
            _db.Students.Add(student);
            await _db.SaveChangesAsync();
        }

        public async Task UpdateAsync(Student student)
        {
            _db.Students.Update(student);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var student = await _db.Students.FindAsync(id);
            if (student != null)
            {
                _db.Students.Remove(student);
                await _db.SaveChangesAsync();
            }
        }

        public Task<int> CountAsync() => _db.Students.CountAsync();
    }
}
