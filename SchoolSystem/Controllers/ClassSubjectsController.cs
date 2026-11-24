using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolSystem.Data.Entities;
using SchoolSystem.Data.Repositories;
using SchoolSystem.Models;

namespace SchoolSystem.Controllers
{
    [Authorize(Roles = "Employee")]
    public class ClassSubjectsController : Controller
    {
        private readonly IClassRepository _classRepository;
        private readonly ICourseSubjectRepository _courseSubjectRepository;
        private readonly IClassSubjectRepository _classSubjectRepository;


        public ClassSubjectsController(
            IClassRepository classRepository,
            ICourseSubjectRepository courseSubjectRepository,
            IClassSubjectRepository classSubjectRepository)
        {
            _classRepository = classRepository;
            _courseSubjectRepository = courseSubjectRepository;
            _classSubjectRepository = classSubjectRepository;
        }


        // GET: ClassSubjects/ManageSubjects/5
        public async Task<IActionResult> ManageSubjects(int id)
        {
            var schoolClass = await _classRepository.GetByIdWithCourseAsync(id);

            if (schoolClass == null)
            {
                return NotFound();
            }

            var courseSubjects = await _courseSubjectRepository.GetByCourseIdAsync(schoolClass.CourseId);

            var classSubjects = await _classSubjectRepository.GetByClassIdAsync(id);

            var model = new ManageClassSubjectsViewModel
            {
                ClassId = schoolClass.Id,
                Name = schoolClass.Name,
                CourseName = schoolClass.Course.Name,

                Subjects = courseSubjects
                    .OrderBy(cs => cs.Subject.Name)
                    .Select(cs => new SubjectSelectionViewModel
                    {
                        SubjectId = cs.SubjectId,
                        Name = cs.Subject.Name,
                        IsSelected = classSubjects
                            .Any(s => s.SubjectId == cs.SubjectId)
                    })
                    .ToList()
            };

            return View(model);
        }


        // POST: ClassSubjects/ManageSubjects
        [HttpPost]
        public async Task<IActionResult> ManageSubjects(int classId, List<int>? selectedSubjectIds)
        {
            var schoolClass = await _classRepository.GetByIdAsync(classId);

            if (schoolClass == null)
            {
                return NotFound();
            }

            selectedSubjectIds ??= new List<int>();

            var courseSubjects = await _courseSubjectRepository.GetByCourseIdAsync(schoolClass.CourseId);

            var validSubjectIds = courseSubjects
                .Where(cs => selectedSubjectIds.Contains(cs.SubjectId))
                .Select(cs => cs.SubjectId)
                .ToList();

            var classSubjects = await _classSubjectRepository.GetByClassIdAsync(classId);

            foreach (var classSubject in classSubjects)
            {
                if (!validSubjectIds.Contains(classSubject.SubjectId))
                {
                    await _classSubjectRepository.DeleteAsync(classSubject);
                }
            }

            foreach (var subjectId in validSubjectIds)
            {
                if (!classSubjects.Any(cs => cs.SubjectId == subjectId))
                {
                    var classSubject = new ClassSubject
                    {
                        ClassId = classId,
                        SubjectId = subjectId
                    };

                    await _classSubjectRepository.CreateAsync(classSubject);
                }
            }

            TempData["Message"] = "Class subjects updated successfully.";

            TempData["MessageType"] = "success";

            return RedirectToAction(
                "Details",
                "Classes",
                new { id = classId });
        }
    }
}