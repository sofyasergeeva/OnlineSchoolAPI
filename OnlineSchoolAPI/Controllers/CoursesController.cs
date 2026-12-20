using OnlineSchoolAPI.DTO;
using OnlineSchoolAPI.Repositories;
using OnlineSchoolAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace OnlineSchoolAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CoursesController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<CoursesController> _logger;

        public CoursesController(IUnitOfWork uow,
            ILogger<CoursesController> logger)
        {
            _logger = logger;
            _unitOfWork = uow;
        }

        [HttpPost]
        public async Task<ActionResult<CourseDTO>> AddCourse(CreateCourseDTO dto)
        {
            var course = dto.ToModel();

            await _unitOfWork.Courses.AddAsync(course);
            await _unitOfWork.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById),
                new { id = course.Id }, course.ToDTO());
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CourseDTO>>> GetAll()
        {
            var courses = await _unitOfWork.Courses.GetAllAsync();

            return Ok(courses.Select(c => c.ToDTO()));
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<CourseDTO>> GetById(int id)
        {
            var course = await _unitOfWork.Courses.GetByIdAsync(id);

            if (course == null)
                return Problem(
                    statusCode: 404,
                    title: "Not Found",
                    detail: $"Курс с ID {id} не найден.",
                    instance: HttpContext.Request.Path);

            return Ok(course.ToDTO());
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<CourseDTO>> UpdateById(int id, CreateCourseDTO dto)
        {
            var course = await _unitOfWork.Courses.GetByIdAsync(id);

            if (course == null)
                return Problem(
                    statusCode: 404,
                    title: "Not Found",
                    detail: $"Курс с ID {id} не найден.",
                    instance: HttpContext.Request.Path);

            course.UpdateModel(dto);

            await _unitOfWork.Courses.UpdateAsync(course);
            await _unitOfWork.SaveChangesAsync();

            return Ok(course.ToDTO());
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult> DeleteById(int id)
        {
            var course = await _unitOfWork.Courses.GetByIdAsync(id);

            if (course != null)
            {
                await _unitOfWork.Courses.RemoveAsync(course);
                await _unitOfWork.SaveChangesAsync();

                return Ok();
            }

            return Problem(
                statusCode: 404,
                title: "Not Found",
                detail: $"Курс с ID {id} не найден.",
                instance: HttpContext.Request.Path);
        }
    }
}