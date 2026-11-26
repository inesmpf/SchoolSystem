using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SchoolSystem.Data.Entities;
using SchoolSystem.Data.Repositories;
using SchoolSystem.Helpers;
using SchoolSystem.Models;
using SchoolSystem.Services;

namespace SchoolSystem.Controllers
{
    [Authorize(Roles = "Employee,Student")]
    public class GradesController : Controller
    {
        private readonly IGradeRepository _gradeRepository;
        private readonly IStudentRepository _studentRepository;
        private readonly IClassRepository _classRepository;
        private readonly IClassSubjectRepository _classSubjectRepository;
        private readonly ISchoolPeriodRepository _schoolPeriodRepository;
        private readonly IGradeCalculationService _gradeCalculationService;
        private readonly IUserHelper _userHelper;


        public GradesController(
            IGradeRepository gradeRepository,
            IStudentRepository studentRepository,
            IClassRepository classRepository,
            IClassSubjectRepository classSubjectRepository,
            ISchoolPeriodRepository schoolPeriodRepository,
            IGradeCalculationService gradeCalculationService,
            IUserHelper userHelper)
        {
            _gradeRepository = gradeRepository;
            _studentRepository = studentRepository;
            _classRepository = classRepository;
            _classSubjectRepository = classSubjectRepository;
            _schoolPeriodRepository = schoolPeriodRepository;
            _gradeCalculationService = gradeCalculationService;
            _userHelper = userHelper;
        }


        // GET: Grades
        [Authorize(Roles = "Employee")]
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
        [Authorize(Roles = "Employee")]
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
        [Authorize(Roles = "Employee")]
        public async Task<IActionResult> Create()
        {
            var model = new GradeEntryViewModel();

            await LoadClassesAsync(model);

            return View(model);
        }


        // POST: Grades/Create
        [Authorize(Roles = "Employee")]
        [HttpPost]
        public async Task<IActionResult> Create(GradeEntryViewModel model)
        {
            var gradedStudents = model.Students
                .Where(s => s.Value.HasValue)
                .ToList();

            if (gradedStudents.Count == 0)
            {
                ModelState.AddModelError(nameof(model.Students), "Please enter at least one grade.");
            }


            if (model.ClassId is int classId && model.ClassSubjectId is int classSubjectId)
            {
                var classSubjects = await _classSubjectRepository.GetByClassIdAsync(classId);

                if (!classSubjects.Any(cs => cs.Id == classSubjectId))
                {
                    ModelState.AddModelError(nameof(model.ClassSubjectId), "The selected subject does not belong to the selected class.");
                }


                var students = await _studentRepository.GetByClassIdWithUserAsync(classId);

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


                if (model.SchoolPeriodId is int schoolPeriodId)
                {
                    var schoolClass = await _classRepository.GetByIdAsync(classId);

                    var schoolPeriod = await _schoolPeriodRepository.GetByIdAsync(schoolPeriodId);

                    if (schoolClass == null ||
                        schoolPeriod == null ||
                        schoolPeriod.AcademicYear != schoolClass.AcademicYear)
                    {
                        ModelState.AddModelError(
                            nameof(model.SchoolPeriodId),
                            "The selected school period does not belong to the selected class.");
                    }

                    else if (schoolPeriod.IsClosed)
                    {
                        ModelState.AddModelError(
                            nameof(model.SchoolPeriodId),
                            "The selected school period is closed.");
                    }
                }
            }


            if (!ModelState.IsValid)
            {
                await LoadClassesAsync(model);
                await LoadSubjectsAsync(model);
                await LoadSchoolPeriodsAsync(model);

                return View(model);
            }


            var grades = gradedStudents
                .Select(s => new Grade
                {
                    StudentId = s.StudentId,
                    ClassSubjectId = model.ClassSubjectId!.Value,
                    SchoolPeriodId = model.SchoolPeriodId!.Value,
                    Value = s.Value!.Value,
                    Type = model.Type!.Value,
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


        // GET: Grades/GetSchoolPeriodsByClass?classId=5
        [Authorize(Roles = "Employee")]
        public async Task<IActionResult> GetSchoolPeriodsByClass(int classId)
        {
            if (classId <= 0)
            {
                return BadRequest();
            }

            var schoolClass = await _classRepository.GetByIdAsync(classId);

            if (schoolClass == null)
            {
                return NotFound();
            }

            var schoolPeriods = await _schoolPeriodRepository.GetByAcademicYearAsync(schoolClass.AcademicYear);

            var result = schoolPeriods
                .Where(sp => !sp.IsClosed)
                .OrderBy(sp => sp.Term)
                .Select(sp => new
                {
                    id = sp.Id,
                    name = sp.Term.GetDisplayName()
                })
                .ToList();

            return Json(result);
        }


        // GET: Grades/GetSubjectsByClass?classId=5
        [Authorize(Roles = "Employee")]
        public async Task<IActionResult> GetSubjectsByClass(int classId)
        {
            if (classId <= 0)
            {
                return BadRequest();
            }

            var classSubjects = await _classSubjectRepository.GetByClassIdAsync(classId);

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
        [Authorize(Roles = "Employee")]
        public async Task<IActionResult> GetStudentsByClass(int classId)
        {
            if (classId <= 0)
            {
                return BadRequest();
            }

            var students = await _studentRepository.GetByClassIdWithUserAsync(classId);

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
        [Authorize(Roles = "Employee")]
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

            if (grade.SchoolPeriod.IsClosed)
            {
                TempData["Message"] = "This grade cannot be edited because its school period is closed.";
                TempData["MessageType"] = "warning";

                return RedirectToAction(nameof(Index));
            }

            var schoolPeriods = await _schoolPeriodRepository.GetByAcademicYearAsync(grade.ClassSubject.Class.AcademicYear);

            var model = new GradeViewModel
            {
                Id = grade.Id,
                StudentId = grade.StudentId,
                ClassSubjectId = grade.ClassSubjectId,
                SchoolPeriodId = grade.SchoolPeriodId,
                Value = grade.Value,
                Type = grade.Type,
                Description = grade.Description,

                StudentNumber = grade.Student.Id,
                StudentName = grade.Student.User.FullName,
                ClassName = grade.ClassSubject.Class.Name,
                SubjectName = grade.ClassSubject.Subject.Name,
                SchoolPeriodName = grade.SchoolPeriod.Term.GetDisplayName(),

                SchoolPeriods = schoolPeriods
                    .Where(sp => !sp.IsClosed)
                    .OrderBy(sp => sp.Term)
                    .Select(sp => new SelectListItem
                    {
                        Value = sp.Id.ToString(),
                        Text = sp.Term.GetDisplayName(),
                        Selected = sp.Id == grade.SchoolPeriodId
                    })
                    .ToList()
            };

            return View(model);
        }


        // POST: Grades/Edit/5
        [Authorize(Roles = "Employee")]
        [HttpPost]
        public async Task<IActionResult> Edit(int id, GradeViewModel model)
        {
            if (id != model.Id)
            {
                return NotFound();
            }

            var gradeWithDetails = await _gradeRepository.GetByIdWithDetailsAsync(id);

            if (gradeWithDetails == null)
            {
                return NotFound();
            }

            if (gradeWithDetails.SchoolPeriod.IsClosed)
            {
                TempData["Message"] = "This grade cannot be edited because its school period is closed.";
                TempData["MessageType"] = "warning";

                return RedirectToAction(nameof(Index));
            }

            if (model.SchoolPeriodId is int schoolPeriodId)
            {
                var schoolPeriod = await _schoolPeriodRepository.GetByIdAsync(schoolPeriodId);

                if (schoolPeriod == null || schoolPeriod.AcademicYear != gradeWithDetails.ClassSubject.Class.AcademicYear)
                {
                    ModelState.AddModelError(nameof(model.SchoolPeriodId), "The selected school period does not belong to this class.");
                }

                else if (schoolPeriod.IsClosed)
                {
                    ModelState.AddModelError(nameof(model.SchoolPeriodId), "The selected school period is closed.");
                }
            }

            if (!ModelState.IsValid)
            {
                var schoolPeriods = await _schoolPeriodRepository.GetByAcademicYearAsync(gradeWithDetails.ClassSubject.Class.AcademicYear);

                model.StudentId = gradeWithDetails.StudentId;
                model.ClassSubjectId = gradeWithDetails.ClassSubjectId;
                model.StudentNumber = gradeWithDetails.Student.Id;
                model.StudentName = gradeWithDetails.Student.User.FullName;
                model.ClassName = gradeWithDetails.ClassSubject.Class.Name;
                model.SubjectName = gradeWithDetails.ClassSubject.Subject.Name;
                model.SchoolPeriodName = gradeWithDetails.SchoolPeriod.Term.GetDisplayName();

                model.SchoolPeriods = schoolPeriods
                    .Where(sp => !sp.IsClosed)
                    .OrderBy(sp => sp.Term)
                    .Select(sp => new SelectListItem
                    {
                        Value = sp.Id.ToString(),
                        Text = sp.Term.GetDisplayName(),
                        Selected = sp.Id == model.SchoolPeriodId
                    })
                    .ToList();

                return View(model);
            }

            var grade = await _gradeRepository.GetByIdAsync(id);

            if (grade == null)
            {
                return NotFound();
            }

            grade.Value = model.Value!.Value;
            grade.Type = model.Type!.Value;
            grade.SchoolPeriodId = model.SchoolPeriodId!.Value;
            grade.Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim();

            await _gradeRepository.UpdateAsync(grade);

            TempData["Message"] = "Grade updated successfully.";
            TempData["MessageType"] = "success";

            return RedirectToAction(nameof(Index));
        }

        // GET: Grades/Delete/5
        [Authorize(Roles = "Employee")]
        public async Task<IActionResult> Delete(int id)
        {
            var grade = await _gradeRepository.GetByIdWithDetailsAsync(id);

            if (grade == null)
            {
                return NotFound();
            }

            if (grade.SchoolPeriod.IsClosed)
            {
                TempData["Message"] = "This grade cannot be deleted because its school period is closed.";
                TempData["MessageType"] = "warning";

                return RedirectToAction(nameof(Index));
            }

            return View(grade);
        }


        // POST: Grades/Delete/5
        [Authorize(Roles = "Employee")]
        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var gradeWithDetails = await _gradeRepository.GetByIdWithDetailsAsync(id);

            if (gradeWithDetails == null)
            {
                return NotFound();
            }

            if (gradeWithDetails.SchoolPeriod.IsClosed)
            {
                TempData["Message"] = "This grade cannot be deleted because its school period is closed.";
                TempData["MessageType"] = "warning";

                return RedirectToAction(nameof(Index));
            }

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

        // GET: Grades/Results
        [Authorize(Roles = "Employee")]
        public async Task<IActionResult> Results()
        {
            var grades = await _gradeRepository
                .GetAllWithDetails()
                .ToListAsync();

            var summaries = new List<GradeSummaryViewModel>();

            var studentSubjects = grades
                .GroupBy(g => new
                {
                    g.StudentId,
                    g.ClassSubjectId,
                    g.SchoolPeriod.AcademicYear
                })
                .ToList();

            foreach (var studentSubject in studentSubjects)
            {
                var subjectGrades = studentSubject.ToList();
                var firstGrade = subjectGrades.First();

                var periodAverages = new List<GradePeriodAverageViewModel>();

                var periods = subjectGrades
                    .GroupBy(g => g.SchoolPeriod.Term)
                    .OrderBy(g => g.Key);

                foreach (var period in periods)
                {
                    var periodAverage = _gradeCalculationService.CalculatePeriodAverage(period);

                    if (periodAverage.HasValue)
                    {
                        periodAverages.Add(new GradePeriodAverageViewModel
                        {
                            Term = period.Key,
                            Average = periodAverage.Value
                        });
                    }
                }

                var finalAverage = _gradeCalculationService.CalculateFinalAverage(subjectGrades);

                if (!finalAverage.HasValue)
                {
                    continue;
                }

                summaries.Add(new GradeSummaryViewModel
                {
                    StudentId = firstGrade.StudentId,
                    StudentNumber = firstGrade.Student.Id,
                    StudentName = firstGrade.Student.User.FullName,
                    ClassName = firstGrade.ClassSubject.Class.Name,
                    AcademicYear = firstGrade.SchoolPeriod.AcademicYear,
                    SubjectName = firstGrade.ClassSubject.Subject.Name,
                    PeriodAverages = periodAverages,
                    FinalAverage = finalAverage.Value,
                    IsApproved = finalAverage.Value >= 10
                });
            }

            summaries = summaries
                .OrderBy(s => s.StudentName)
                .ThenBy(s => s.SubjectName)
                .ToList();

            return View(summaries);
        }

        // GET: Grades/MyGrades
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> MyGrades()
        {
            var user = await _userHelper.GetUserByEmailAsync(User.Identity!.Name!);

            if (user == null)
            {
                return NotFound();
            }

            var student = await _studentRepository.GetByUserIdAsync(user.Id);

            if (student == null)
            {
                return NotFound();
            }

            var grades = await _gradeRepository
                .GetAllWithDetails()
                .Where(g => g.StudentId == student.Id)
                .OrderBy(g => g.ClassSubject.Subject.Name)
                .ThenBy(g => g.SchoolPeriod.Term)
                .ToListAsync();

            var model = new List<StudentSubjectGradesViewModel>();

            var studentSubjects = grades
                .GroupBy(g => new
                {
                    g.ClassSubjectId,
                    g.SchoolPeriod.AcademicYear
                })
                .ToList();

            foreach (var studentSubject in studentSubjects)
            {
                var subjectGrades = studentSubject.ToList();
                var firstGrade = subjectGrades.First();

                var periodAverages = new List<GradePeriodAverageViewModel>();

                var periods = subjectGrades
                    .GroupBy(g => g.SchoolPeriod.Term)
                    .OrderBy(g => g.Key);

                foreach (var period in periods)
                {
                    var periodAverage =
                        _gradeCalculationService.CalculatePeriodAverage(period);

                    if (periodAverage.HasValue)
                    {
                        periodAverages.Add(new GradePeriodAverageViewModel
                        {
                            Term = period.Key,
                            Average = periodAverage.Value
                        });
                    }
                }

                var finalAverage = _gradeCalculationService.CalculateFinalAverage(subjectGrades);

                if (!finalAverage.HasValue)
                {
                    continue;
                }

                model.Add(new StudentSubjectGradesViewModel
                {
                    ClassName = firstGrade.ClassSubject.Class.Name,
                    AcademicYear = firstGrade.SchoolPeriod.AcademicYear,
                    SubjectName = firstGrade.ClassSubject.Subject.Name,

                    Grades = subjectGrades
                        .OrderBy(g => g.SchoolPeriod.Term)
                        .Select(g => new StudentGradeItemViewModel
                        {
                            Value = g.Value,
                            Type = g.Type,
                            Term = g.SchoolPeriod.Term,
                            Description = g.Description
                        })
                        .ToList(),

                    PeriodAverages = periodAverages,
                    FinalAverage = finalAverage.Value,
                    IsApproved = finalAverage.Value >= 10
                });
            }

            model = model
                .OrderBy(m => m.SubjectName)
                .ToList();

            return View(model);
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

            var classSubjects = await _classSubjectRepository.GetByClassIdAsync(classId);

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


        private async Task LoadSchoolPeriodsAsync(GradeEntryViewModel model)
        {
            model.SchoolPeriods = new List<SelectListItem>();

            if (model.ClassId is not int classId)
            {
                return;
            }

            var schoolClass = await _classRepository.GetByIdAsync(classId);

            if (schoolClass == null)
            {
                return;
            }

            var schoolPeriods = await _schoolPeriodRepository.GetByAcademicYearAsync(schoolClass.AcademicYear);

            model.SchoolPeriods = schoolPeriods
                .Where(sp => !sp.IsClosed)
                .OrderBy(sp => sp.Term)
                .Select(sp => new SelectListItem
                {
                    Value = sp.Id.ToString(),
                    Text = sp.Term.GetDisplayName(),
                    Selected = sp.Id == model.SchoolPeriodId
                })
                .ToList();
        }
    }
}