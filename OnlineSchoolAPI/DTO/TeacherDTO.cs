using System.ComponentModel.DataAnnotations;

namespace OnlineSchoolAPI.DTO
{
    public class TeacherDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Specialization { get; set; } = string.Empty;
    }

    public class CreateTeacherDTO
    {
        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string Specialization { get; set; } = string.Empty;
    }
}