using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SchoolSystem.Data.Entities;
using SchoolSystem.Data.Repositories;

namespace SchoolSystem.Controllers.API
{
    [Route("api/[controller]")]
    [ApiController]
    [IgnoreAntiforgeryToken]
    public class SubjectsController : Controller
    {
        private readonly ISubjectRepository _subjectRepository;

        public SubjectsController(ISubjectRepository subjectRepository)
        {
            _subjectRepository = subjectRepository;
        }


        /// <summary>
        /// Gets all registered subjects
        /// </summary>
        /// <returns>Subjects list</returns>
        // GET: api/Subjects
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var subjects = await _subjectRepository
                .GetAll()
                .OrderBy(s => s.Name)
                .Select(s => new
                {
                    s.Id,
                    s.Name,
                    s.WeeklyHours,
                    s.TotalHours
                })
                .ToListAsync();

            return Ok(subjects);
        }


        /// <summary>
        /// Gets a subject by its ID
        /// </summary>
        /// <param name="id">Subject ID</param>
        /// <returns>Subject</returns>
        // GET: api/Subjects/5
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var subject = await _subjectRepository.GetByIdAsync(id);

            if (subject == null)
            {
                return NotFound("Subject does not exist.");
            }

            return Ok(new
            {
                subject.Id,
                subject.Name,
                subject.WeeklyHours,
                subject.TotalHours
            });
        }


        /// <summary>
        /// Creates a new subject
        /// </summary>
        /// <param name="newSubject">New subject</param>
        /// <returns>Status</returns>
        // POST: api/Subjects
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Subject newSubject)
        {

            if (newSubject == null)
            {
                return BadRequest("No subject data was provided.");
            }

            newSubject.Name = newSubject.Name.Trim();

            if (await _subjectRepository.ExistsByNameAsync(newSubject.Name))
            {
                return Conflict("A subject with this name already exists.");
            }

            await _subjectRepository.CreateAsync(newSubject);

            return Ok();
        }


        /// <summary>
        /// Updates an existing subject
        /// </summary>
        /// <param name="changedSubject">Changed subject</param>
        /// <returns>Status</returns>
        // PUT: api/Subjects
        [HttpPut]
        public async Task<IActionResult> Put([FromBody] Subject changedSubject)
        {
            if (changedSubject == null)
            {
                return BadRequest("No subject data was provided.");
            }

            var subject = await _subjectRepository.GetByIdAsync(changedSubject.Id);

            if (subject == null)
            {
                return NotFound("No subject with this ID exists to be updated.");
            }

            changedSubject.Name = changedSubject.Name.Trim();

            if (await _subjectRepository.ExistsByNameAsync(changedSubject.Name, changedSubject.Id))
            {
                return Conflict("A subject with this name already exists.");
            }

            subject.Name = changedSubject.Name;
            subject.WeeklyHours = changedSubject.WeeklyHours;
            subject.TotalHours = changedSubject.TotalHours;

            await _subjectRepository.UpdateAsync(subject);

            return Ok();
        }


        /// <summary>
        /// Deletes a subject by its ID
        /// </summary>
        /// <param name="id">Subject ID</param>
        /// <returns>Status</returns>
        // DELETE: api/Subjects/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSubject(int id)
        {
            var subject = await _subjectRepository.GetByIdAsync(id);

            if (subject == null)
            {
                return NotFound("No subject with this ID exists to be deleted.");
            }

            try
            {
                await _subjectRepository.DeleteAsync(subject);
            }
            catch (DbUpdateException)
            {
                return Conflict("The subject cannot be deleted because it is associated with other records.");
            }

            return Ok();
        }
    }
}