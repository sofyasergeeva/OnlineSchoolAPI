using OnlineSchoolAPI.DTO;
using OnlineSchoolAPI.Repositories;
using OnlineSchoolAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace OnlineSchoolAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<StudentsController> _logger;

        public StudentsController(IUnitOfWork uow,
            ILogger<StudentsController> logger)
        {
            _logger = logger;
            _unitOfWork = uow;
        }

        [HttpPost]
        public async Task<ActionResult<StudentDTO>> AddStudent(CreateStudentDTO dto)
        {
            var student = dto.ToModel();

            await _unitOfWork.Students.AddAsync(student);
            await _unitOfWork.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById),
                new { id = student.Id }, student.ToDTO());
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<StudentDTO>>> GetAll()
        {
            var students = await _unitOfWork.Students.GetAllAsync();

            return Ok(students.Select(s => s.ToDTO()));
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<StudentDTO>> GetById(int id)
        {
            var student = await _unitOfWork.Students.GetByIdAsync(id);

            if (student == null)
                return Problem(
                    statusCode: 404,
                    title: "Not Found",
                    detail: $"Ученик с ID {id} не найден.",
                    instance: HttpContext.Request.Path);

            return Ok(student.ToDTO());
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<StudentDTO>> UpdateById(int id, CreateStudentDTO dto)
        {
            var student = await _unitOfWork.Students.GetByIdAsync(id);

            if (student == null)
                return Problem(
                    statusCode: 404,
                    title: "Not Found",
                    detail: $"Ученик с ID {id} не найден.",
                    instance: HttpContext.Request.Path);

            student.UpdateModel(dto);

            await _unitOfWork.Students.UpdateAsync(student);
            await _unitOfWork.SaveChangesAsync();

            return Ok(student.ToDTO());
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult> DeleteById(int id)
        {
            var student = await _unitOfWork.Students.GetByIdAsync(id);

            if (student != null)
            {
                await _unitOfWork.Students.RemoveAsync(student);
                await _unitOfWork.SaveChangesAsync();

                return Ok();
            }

            return Problem(
                statusCode: 404,
                title: "Not Found",
                detail: $"Ученик с ID {id} не найден.",
                instance: HttpContext.Request.Path);
        }
    }
}