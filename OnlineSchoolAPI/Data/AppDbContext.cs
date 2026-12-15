using Microsoft.EntityFrameworkCore;
using OnlineSchoolAPI.Models;

namespace OnlineSchoolAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Student> Students { get; set; }
        public DbSet<Teacher> Teachers { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Course>()
                .HasOne(c => c.Teacher)
                .WithMany(t => t.Courses)
                .HasForeignKey(c => c.TeacherId);

            modelBuilder.Entity<Enrollment>()
                .HasOne(e => e.Student)
                .WithMany(s => s.Enrollments)
                .HasForeignKey(e => e.StudentId);

            modelBuilder.Entity<Enrollment>()
                .HasOne(e => e.Course)
                .WithMany(c => c.Enrollments)
                .HasForeignKey(e => e.CourseId);

            modelBuilder.Entity<Teacher>().HasData(
                new Teacher { Id = 1, Name = "Иван Петров", Specialization = "C#" },
                new Teacher { Id = 2, Name = "Анна Смирнова", Specialization = "Веб-разработка" },
                new Teacher { Id = 3, Name = "Алексей Иванов", Specialization = "Python" },
                new Teacher { Id = 4, Name = "Мария Соколова", Specialization = "Базы данных" },
                new Teacher { Id = 5, Name = "Ольга Волкова", Specialization = "UX/UI-дизайн" }
            );

            modelBuilder.Entity<Student>().HasData(
                new Student { Id = 1, Name = "Алина Иванова", Email = "alina@example.com" },
                new Student { Id = 2, Name = "Дмитрий Орлов", Email = "dmitry@example.com" },
                new Student { Id = 3, Name = "Елена Попова", Email = "elena@example.com" },
                new Student { Id = 4, Name = "Артём Кузнецов", Email = "artem@example.com" },
                new Student { Id = 5, Name = "Виктория Морозова", Email = "victoria@example.com" }
            );

            modelBuilder.Entity<Course>().HasData(
                new Course { Id = 1, Name = "Основы C#", Description = "Изучение языка C#", Price = 5000, TeacherId = 1 },
                new Course { Id = 2, Name = "Веб-разработка", Description = "Создание веб-приложений", Price = 7000, TeacherId = 2 },
                new Course { Id = 3, Name = "Основы Python", Description = "Изучение языка Python", Price = 4500, TeacherId = 3 },
                new Course { Id = 4, Name = "Базы данных", Description = "Работа с SQL", Price = 4000, TeacherId = 4 },
                new Course { Id = 5, Name = "UX/UI-дизайн", Description = "Проектирование интерфейсов", Price = 6000, TeacherId = 5 }
            );

            modelBuilder.Entity<Enrollment>().HasData(
                new Enrollment { Id = 1, StudentId = 1, CourseId = 1, EnrollmentDate = new DateTime(2026, 12, 1, 0, 0, 0, DateTimeKind.Utc), Status = "Обучается" },
                new Enrollment { Id = 2, StudentId = 1, CourseId = 2, EnrollmentDate = new DateTime(2026, 12, 2, 0, 0, 0, DateTimeKind.Utc), Status = "Обучается" },
                new Enrollment { Id = 3, StudentId = 2, CourseId = 1, EnrollmentDate = new DateTime(2026, 12, 3, 0, 0, 0, DateTimeKind.Utc), Status = "Обучается" },
                new Enrollment { Id = 4, StudentId = 3, CourseId = 3, EnrollmentDate = new DateTime(2026, 12, 4, 0, 0, 0, DateTimeKind.Utc), Status = "Завершено" },
                new Enrollment { Id = 5, StudentId = 4, CourseId = 4, EnrollmentDate = new DateTime(2026, 12, 5, 0, 0, 0, DateTimeKind.Utc), Status = "Отменено" }
            );
        }
    }
}