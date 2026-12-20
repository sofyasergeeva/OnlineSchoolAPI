using OnlineSchoolAPI.Models;
using OnlineSchoolAPI.Data;

namespace OnlineSchoolAPI.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;

        public UnitOfWork(AppDbContext context)
        {
            _context = context;

            Students = new Repository<Student>(_context);
            Teachers = new Repository<Teacher>(_context);
            Courses = new Repository<Course>(_context);
            Enrollments = new Repository<Enrollment>(_context);
        }

        public IRepository<Student> Students { get; }
        public IRepository<Teacher> Teachers { get; }
        public IRepository<Course> Courses { get; }
        public IRepository<Enrollment> Enrollments { get; }

        public async Task SaveChangesAsync() => await _context.SaveChangesAsync();
    }
}