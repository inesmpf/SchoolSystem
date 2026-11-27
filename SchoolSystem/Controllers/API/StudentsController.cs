using Microsoft.AspNetCore.Mvc;
using SchoolSystem.Data.Repositories;

namespace SchoolSystem.Controllers.API
{
    [Route("api/[controller]")]
    [ApiController]
    [IgnoreAntiforgeryToken]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentRepository _studentRepository;
        private readonly IClassRepository _classRepository;


        public StudentsController(
            IStudentRepository studentRepository,
            IClassRepository classRepository)
        {
            _studentRepository = studentRepository;
            _classRepository = classRepository;
        }


        // GET: api/Students/Class/5
        [HttpGet("Class/{classId}")]
        public async Task<IActionResult> GetByClass(int classId)
        {
            if (classId <= 0)
            {
                return BadRequest();
            }

            var classExists = await _classRepository.ExistAsync(classId);

            if (!classExists)
            {
                return NotFound();
            }

            var students = await _studentRepository.GetByClassIdWithUserAsync(classId);

            var result = students
                .OrderBy(s => s.User.FirstName)
                .ThenBy(s => s.User.LastName)
                .Select(s => new
                {
                    id = s.Id,
                    studentNumber = s.Id,
                    name = $"{s.User.FirstName} {s.User.LastName}"
                })
                .ToList();

            return Ok(result);
        }
    }
}