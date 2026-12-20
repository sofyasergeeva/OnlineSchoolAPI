using OnlineSchoolAPI.DTO;
using OnlineSchoolAPI.Repositories;
using OnlineSchoolAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace OnlineSchoolAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TeachersController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<TeachersController> _logger;

        public TeachersController(IUnitOfWork uow,
            ILogger<TeachersController> logger)
        {
            _logger = logger;
            _unitOfWork = uow;
        }

        [HttpPost]
        public async Task<ActionResult<TeacherDTO>> AddTeacher(CreateTeacherDTO dto)
        {
            var teacher = dto.ToModel();

            await _unitOfWork.Teachers.AddAsync(teacher);
            await _unitOfWork.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById),
                new { id = teacher.Id }, teacher.ToDTO());
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TeacherDTO>>> GetAll()
        {
            var teachers = await _unitOfWork.Teachers.GetAllAsync();

            return Ok(teachers.Select(t => t.ToDTO()));
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<TeacherDTO>> GetById(int id)
        {
            var teacher = await _unitOfWork.Teachers.GetByIdAsync(id);

            if (teacher == null)
                return Problem(
                    statusCode: 404,
                    title: "Not Found",
                    detail: $"Преподаватель с ID {id} не найден.",
                    instance: HttpContext.Request.Path);

            return Ok(teacher.ToDTO());
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<TeacherDTO>> UpdateById(int id, CreateTeacherDTO dto)
        {
            var teacher = await _unitOfWork.Teachers.GetByIdAsync(id);

            if (teacher == null)
                return Problem(
                    statusCode: 404,
                    title: "Not Found",
                    detail: $"Преподаватель с ID {id} не найден.",
                    instance: HttpContext.Request.Path);

            teacher.UpdateModel(dto);

            await _unitOfWork.Teachers.UpdateAsync(teacher);
            await _unitOfWork.SaveChangesAsync();

            return Ok(teacher.ToDTO());
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult> DeleteById(int id)
        {
            var teacher = await _unitOfWork.Teachers.GetByIdAsync(id);

            if (teacher != null)
            {
                await _unitOfWork.Teachers.RemoveAsync(teacher);
                await _unitOfWork.SaveChangesAsync();

                return Ok();
            }

            return Problem(
                statusCode: 404,
                title: "Not Found",
                detail: $"Преподаватель с ID {id} не найден.",
                instance: HttpContext.Request.Path);
        }
    }
}