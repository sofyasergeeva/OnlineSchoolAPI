using OnlineSchoolAPI.Models;

namespace OnlineSchoolAPI.Repositories
{
    public interface IUnitOfWork
    {
        IRepository<Student> Students { get; }
        IRepository<Teacher> Teachers { get; }
        IRepository<Course> Courses { get; }
        IRepository<Enrollment> Enrollments { get; }

        Task SaveChangesAsync();
    }
}