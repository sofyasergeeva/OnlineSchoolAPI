using OnlineSchoolAPI.DTO;
using OnlineSchoolAPI.Models;

namespace OnlineSchoolAPI.Services
{
    public static class Mapper
    {
        public static StudentDTO ToDTO(this Student s) => new StudentDTO()
        {
            Id = s.Id,
            Name = s.Name,
            Email = s.Email
        };

        public static Student ToModel(this CreateStudentDTO dto) => new Student()
        {
            Name = dto.Name,
            Email = dto.Email
        };

        public static void UpdateModel(this Student s, CreateStudentDTO dto)
        {
            s.Name = dto.Name;
            s.Email = dto.Email;
        }

        public static TeacherDTO ToDTO(this Teacher t) => new TeacherDTO()
        {
            Id = t.Id,
            Name = t.Name,
            Specialization = t.Specialization
        };

        public static Teacher ToModel(this CreateTeacherDTO dto) => new Teacher()
        {
            Name = dto.Name,
            Specialization = dto.Specialization
        };

        public static void UpdateModel(this Teacher t, CreateTeacherDTO dto)
        {
            t.Name = dto.Name;
            t.Specialization = dto.Specialization;
        }

        public static CourseDTO ToDTO(this Course c) => new CourseDTO()
        {
            Id = c.Id,
            Name = c.Name,
            Description = c.Description,
            Price = c.Price,
            TeacherId = c.TeacherId
        };

        public static Course ToModel(this CreateCourseDTO dto) => new Course()
        {
            Name = dto.Name,
            Description = dto.Description,
            Price = dto.Price,
            TeacherId = dto.TeacherId
        };

        public static void UpdateModel(this Course c, CreateCourseDTO dto)
        {
            c.Name = dto.Name;
            c.Description = dto.Description;
            c.Price = dto.Price;
            c.TeacherId = dto.TeacherId;
        }

        public static EnrollmentDTO ToDTO(this Enrollment e) => new EnrollmentDTO()
        {
            Id = e.Id,
            EnrollmentDate = e.EnrollmentDate,
            Status = e.Status,
            StudentId = e.StudentId,
            CourseId = e.CourseId
        };

        public static Enrollment ToModel(this CreateEnrollmentDTO dto) => new Enrollment()
        {
            EnrollmentDate = dto.EnrollmentDate!.Value.ToUniversalTime(),
            Status = dto.Status,
            StudentId = dto.StudentId,
            CourseId = dto.CourseId
        };

        public static void UpdateModel(this Enrollment e, CreateEnrollmentDTO dto)
        {
            e.EnrollmentDate = dto.EnrollmentDate!.Value.ToUniversalTime();
            e.Status = dto.Status;
            e.StudentId = dto.StudentId;
            e.CourseId = dto.CourseId;
        }
    }
}