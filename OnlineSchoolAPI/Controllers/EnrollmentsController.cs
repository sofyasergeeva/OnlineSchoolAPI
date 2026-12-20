using OnlineSchoolAPI.DTO;
using OnlineSchoolAPI.Repositories;
using OnlineSchoolAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace OnlineSchoolAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EnrollmentsController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<EnrollmentsController> _logger;

        public EnrollmentsController(IUnitOfWork uow,
            ILogger<EnrollmentsController> logger)
        {
            _logger = logger;
            _unitOfWork = uow;
        }

        [HttpPost]
        public async Task<ActionResult<EnrollmentDTO>> AddEnrollment(CreateEnrollmentDTO dto)
        {
            var enrollment = dto.ToModel();

            await _unitOfWork.Enrollments.AddAsync(enrollment);
            await _unitOfWork.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById),
                new { id = enrollment.Id }, enrollment.ToDTO());
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<EnrollmentDTO>>> GetAll()
        {
            var enrollments = await _unitOfWork.Enrollments.GetAllAsync();

            return Ok(enrollments.Select(e => e.ToDTO()));
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<EnrollmentDTO>> GetById(int id)
        {
            var enrollment = await _unitOfWork.Enrollments.GetByIdAsync(id);

            if (enrollment == null)
                return Problem(
                    statusCode: 404,
                    title: "Not Found",
                    detail: $"Запись на курс с ID {id} не найдена.",
                    instance: HttpContext.Request.Path);

            return Ok(enrollment.ToDTO());
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<EnrollmentDTO>> UpdateById(int id, CreateEnrollmentDTO dto)
        {
            var enrollment = await _unitOfWork.Enrollments.GetByIdAsync(id);

            if (enrollment == null)
                return Problem(
                    statusCode: 404,
                    title: "Not Found",
                    detail: $"Запись на курс с ID {id} не найдена.",
                    instance: HttpContext.Request.Path);

            enrollment.UpdateModel(dto);

            await _unitOfWork.Enrollments.UpdateAsync(enrollment);
            await _unitOfWork.SaveChangesAsync();

            return Ok(enrollment.ToDTO());
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult> DeleteById(int id)
        {
            var enrollment = await _unitOfWork.Enrollments.GetByIdAsync(id);

            if (enrollment != null)
            {
                await _unitOfWork.Enrollments.RemoveAsync(enrollment);
                await _unitOfWork.SaveChangesAsync();

                return Ok();
            }

            return Problem(
                statusCode: 404,
                title: "Not Found",
                detail: $"Запись на курс с ID {id} не найдена.",
                instance: HttpContext.Request.Path);
        }
    }
}