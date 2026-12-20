using System.ComponentModel.DataAnnotations;

namespace OnlineSchoolAPI.DTO
{
    public class EnrollmentDTO
    {
        public int Id { get; set; }
        public DateTime EnrollmentDate { get; set; }
        public string Status { get; set; } = string.Empty;
        public int StudentId { get; set; }
        public int CourseId { get; set; }
    }

    public class CreateEnrollmentDTO
    {
        [Required]
        public DateTime? EnrollmentDate { get; set; }

        [Required]
        public string Status { get; set; } = string.Empty;

        [Range(1, int.MaxValue)]
        public int StudentId { get; set; }

        [Range(1, int.MaxValue)]
        public int CourseId { get; set; }
    }
}