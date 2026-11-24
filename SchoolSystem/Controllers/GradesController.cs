using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SchoolSystem.Data.Entities;
using SchoolSystem.Data.Repositories;
using SchoolSystem.Models;

namespace SchoolSystem.Controllers
{
    [Authorize(Roles = "Employee")]
    public class GradesController : Controller
    {
        private readonly IGradeRepository _gradeRepository;
        private readonly IStudentRepository _studentRepository;
        private readonly IClassRepository _classRepository;
        private readonly IClassSubjectRepository _classSubjectRepository;

        public GradesController(
            IGradeRepository gradeRepository,
            IStudentRepository studentRepository,
            IClassRepository classRepository,
            IClassSubjectRepository classSubjectRepository)
        {
            _gradeRepository = gradeRepository;
            _studentRepository = studentRepository;
            _classRepository = classRepository;
            _classSubjectRepository = classSubjectRepository;
        }


        // GET: Grades
        public async Task<IActionResult> Index()
        {
            var grades = await _gradeRepository
                .GetAllWithDetails()
                .OrderBy(g => g.Student.User.FirstName)
                .ThenBy(g => g.Student.User.LastName)
                .ThenBy(g => g.ClassSubject.Subject.Name)
                .ToListAsync();

            return View(grades);
        }


        // GET: Grades/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var grade = await _gradeRepository.GetByIdWithDetailsAsync(id);

            if (grade == null)
            {
                return NotFound();
            }

            return View(grade);
        }


        // GET: Grades/Create
        public async Task<IActionResult> Create()
        {
            var model = new GradeEntryViewModel();

            await LoadClassesAsync(model);

            return View(model);
        }


        // POST: Grades/Create
        [HttpPost]
        public async Task<IActionResult> Create(GradeEntryViewModel model)
        {
            var gradedStudents = model.Students
                .Where(s => s.Value.HasValue)
                .ToList();

            if (gradedStudents.Count == 0)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Please enter at least one grade.");
            }


            if (model.ClassId is int classId &&
                model.ClassSubjectId is int classSubjectId)
            {
                var classSubjects =
                    await _classSubjectRepository.GetByClassIdAsync(classId);

                if (!classSubjects.Any(cs => cs.Id == classSubjectId))
                {
                    ModelState.AddModelError(
                        nameof(model.ClassSubjectId),
                        "The selected subject does not belong to the selected class.");
                }


                var students =
                    await _studentRepository.GetByClassIdWithUserAsync(classId);

                foreach (var student in gradedStudents)
                {
                    if (!students.Any(s => s.Id == student.StudentId))
                    {
                        ModelState.AddModelError(
                            string.Empty,
                            "One or more students do not belong to the selected class.");

                        break;
                    }
                }
            }


            if (!ModelState.IsValid)
            {
                await LoadClassesAsync(model);
                await LoadSubjectsAsync(model);

                return View(model);
            }


            var grades = gradedStudents
                .Select(s => new Grade
                {
                    StudentId = s.StudentId,
                    ClassSubjectId = model.ClassSubjectId!.Value,
                    Value = s.Value!.Value,
                    Type = model.Type!.Value,
                    Term = model.Term!.Value,
                    Description = string.IsNullOrWhiteSpace(model.Description)
                        ? null
                        : model.Description.Trim()
                })
                .ToList();


            await _gradeRepository.CreateRangeAsync(grades);


            TempData["Message"] = "Grades added successfully.";
            TempData["MessageType"] = "success";

            return RedirectToAction(nameof(Index));
        }


        // GET: Grades/GetSubjectsByClass?classId=5
        public async Task<IActionResult> GetSubjectsByClass(int classId)
        {
            if (classId <= 0)
            {
                return BadRequest();
            }

            var classSubjects =
                await _classSubjectRepository.GetByClassIdAsync(classId);

            var subjects = classSubjects
                .OrderBy(cs => cs.Subject.Name)
                .Select(cs => new
                {
                    id = cs.Id,
                    name = cs.Subject.Name
                })
                .ToList();

            return Json(subjects);
        }


        // GET: Grades/GetStudentsByClass?classId=5
        public async Task<IActionResult> GetStudentsByClass(int classId)
        {
            if (classId <= 0)
            {
                return BadRequest();
            }

            var students =
                await _studentRepository.GetByClassIdWithUserAsync(classId);

            var result = students
                .OrderBy(s => s.User.FirstName)
                .ThenBy(s => s.User.LastName)
                .Select(s => new
                {
                    studentId = s.Id,
                    studentNumber = s.Id,
                    studentName = $"{s.User.FirstName} {s.User.LastName}",
                    value = (decimal?)null
                })
                .ToList();

            return Json(result);
        }


        // GET: Grades/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var grade = await _gradeRepository.GetByIdWithDetailsAsync(id.Value);

            if (grade == null)
            {
                return NotFound();
            }

            var model = new GradeViewModel
            {
                Id = grade.Id,
                StudentId = grade.StudentId,
                ClassSubjectId = grade.ClassSubjectId,
                Value = grade.Value,
                Type = grade.Type,
                Term = grade.Term,
                Description = grade.Description,

                StudentNumber = grade.Student.Id,
                StudentName = grade.Student.User.FullName,
                ClassName = grade.ClassSubject.Class.Name,
                SubjectName = grade.ClassSubject.Subject.Name
            };

            return View(model);
        }


        // POST: Grades/Edit/5
        [HttpPost]
        public async Task<IActionResult> Edit(int id, GradeViewModel model)
        {
            if (id != model.Id)
            {
                return NotFound();
            }

            var grade = await _gradeRepository.GetByIdAsync(id);

            if (grade == null)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                var gradeWithDetails =
                    await _gradeRepository.GetByIdWithDetailsAsync(id);

                if (gradeWithDetails == null)
                {
                    return NotFound();
                }

                model.StudentId = gradeWithDetails.StudentId;
                model.ClassSubjectId = gradeWithDetails.ClassSubjectId;
                model.StudentNumber = gradeWithDetails.Student.Id;
                model.StudentName = gradeWithDetails.Student.User.FullName;
                model.ClassName = gradeWithDetails.ClassSubject.Class.Name;
                model.SubjectName = gradeWithDetails.ClassSubject.Subject.Name;

                return View(model);
            }

            grade.Value = model.Value!.Value;
            grade.Type = model.Type!.Value;
            grade.Term = model.Term!.Value;
            grade.Description = string.IsNullOrWhiteSpace(model.Description)
                ? null
                : model.Description.Trim();

            await _gradeRepository.UpdateAsync(grade);

            TempData["Message"] = "Grade updated successfully.";
            TempData["MessageType"] = "success";

            return RedirectToAction(nameof(Index));
        }


        // GET: Grades/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var grade = await _gradeRepository.GetByIdWithDetailsAsync(id);

            if (grade == null)
            {
                return NotFound();
            }

            return View(grade);
        }


        // POST: Grades/Delete/5
        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var grade = await _gradeRepository.GetByIdAsync(id);

            if (grade == null)
            {
                return NotFound();
            }

            await _gradeRepository.DeleteAsync(grade);

            TempData["Message"] = "Grade deleted successfully.";
            TempData["MessageType"] = "success";

            return RedirectToAction(nameof(Index));
        }


        private async Task LoadClassesAsync(GradeEntryViewModel model)
        {
            var classes = await _classRepository
                .GetAllWithCourse()
                .OrderBy(c => c.Name)
                .ToListAsync();

            model.Classes = classes
                .Select(c => new SelectListItem
                {
                    Value = c.Id.ToString(),
                    Text = $"{c.Name} - {c.Course.Name} ({c.AcademicYear})",
                    Selected = c.Id == model.ClassId
                })
                .ToList();
        }


        private async Task LoadSubjectsAsync(GradeEntryViewModel model)
        {
            model.Subjects = new List<SelectListItem>();

            if (model.ClassId is not int classId)
            {
                return;
            }

            var classSubjects =
                await _classSubjectRepository.GetByClassIdAsync(classId);

            model.Subjects = classSubjects
                .OrderBy(cs => cs.Subject.Name)
                .Select(cs => new SelectListItem
                {
                    Value = cs.Id.ToString(),
                    Text = cs.Subject.Name,
                    Selected = cs.Id == model.ClassSubjectId
                })
                .ToList();
        }
    }
}