using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SchoolSystem.Data.Entities;
using SchoolSystem.Data.Repositories;
using SchoolSystem.Models;

namespace SchoolSystem.Controllers
{
    [Authorize(Roles = "Employee")]
    public class CourseSubjectsController : Controller
    {
        private readonly ICourseRepository _courseRepository;
        private readonly ISubjectRepository _subjectRepository;
        private readonly ICourseSubjectRepository _courseSubjectRepository;


        public CourseSubjectsController(
            ICourseRepository courseRepository,
            ISubjectRepository subjectRepository,
            ICourseSubjectRepository courseSubjectRepository)
        {
            _courseRepository = courseRepository;
            _subjectRepository = subjectRepository;
            _courseSubjectRepository = courseSubjectRepository;
        }


        // GET: CourseSubjects/ManageSubjects/5
        public async Task<IActionResult> ManageSubjects(int id)
        {
            var course = await _courseRepository.GetByIdAsync(id);

            if (course == null)
            {
                return NotFound();
            }

            var subjects = await _subjectRepository
                .GetAll()
                .OrderBy(s => s.Name)
                .ToListAsync();

            var courseSubjects =
                await _courseSubjectRepository.GetByCourseIdAsync(id);

            var model = new ManageCourseSubjectsViewModel
            {
                CourseId = course.Id,
                Name = course.Name,

                Subjects = subjects.Select(s => new SubjectSelectionViewModel
                {
                    SubjectId = s.Id,
                    Name = s.Name,
                    IsSelected = courseSubjects.Any(cs => cs.SubjectId == s.Id)

                }).ToList()
            };

            return View(model);
        }


        // POST: CourseSubjects/ManageSubjects/5
        [HttpPost]
        public async Task<IActionResult> ManageSubjects(int courseId, List<int> selectedSubjectIds)
        {
            var course = await _courseRepository.GetByIdAsync(courseId);

            if (course == null)
            {
                return NotFound();
            }

            var validSubjectIds = await _subjectRepository
                .GetAll()
                .Where(s => selectedSubjectIds.Contains(s.Id))
                .Select(s => s.Id)
                .ToListAsync();

            var courseSubjects = await _courseSubjectRepository.GetByCourseIdAsync(courseId);

            foreach (var courseSubject in courseSubjects)
            {
                if (!validSubjectIds.Contains(courseSubject.SubjectId))
                {
                    await _courseSubjectRepository.DeleteAsync(courseSubject);
                }
            }

            foreach (var subjectId in validSubjectIds)
            {
                if (!courseSubjects.Any(cs => cs.SubjectId == subjectId))
                {
                    var courseSubject = new CourseSubject
                    {
                        CourseId = courseId,
                        SubjectId = subjectId
                    };

                    await _courseSubjectRepository.CreateAsync(courseSubject);
                }
            }

            TempData["Message"] = "Course subjects updated successfully.";
            TempData["MessageType"] = "success";

            return RedirectToAction(nameof(ManageSubjects), new { id = courseId });
        }
    }
}