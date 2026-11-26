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
    public class AbsencesController : Controller
    {
        private readonly IAbsenceRepository _absenceRepository;
        private readonly IClassRepository _classRepository;
        private readonly IClassSubjectRepository _classSubjectRepository;
        private readonly IStudentRepository _studentRepository;
        private readonly ISchoolSettingRepository _schoolSettingRepository;
        private readonly IAbsenceCalculationService _absenceCalculationService;
        private readonly IUserHelper _userHelper;

        public AbsencesController(
            IAbsenceRepository absenceRepository,
            IClassRepository classRepository,
            IClassSubjectRepository classSubjectRepository,
            IStudentRepository studentRepository,
            ISchoolSettingRepository schoolSettingRepository,
            IAbsenceCalculationService absenceCalculationService,
            IUserHelper userHelper)
        {
            _absenceRepository = absenceRepository;
            _classRepository = classRepository;
            _classSubjectRepository = classSubjectRepository;
            _studentRepository = studentRepository;
            _schoolSettingRepository = schoolSettingRepository;
            _absenceCalculationService = absenceCalculationService;
            _userHelper = userHelper;
        }


        // GET: Absences
        [Authorize(Roles = "Employee")]
        public async Task<IActionResult> Index()
        {
            var absences = await _absenceRepository
                .GetAllWithDetails()
                .OrderByDescending(a => a.Date)
                .ThenBy(a => a.Student.User.FirstName)
                .ThenBy(a => a.Student.User.LastName)
                .Select(a => new AbsenceListViewModel
                {
                    Id = a.Id,
                    StudentName = a.Student.User.FullName,
                    ClassName = a.ClassSubject.Class.Name,
                    SubjectName = a.ClassSubject.Subject.Name,
                    Date = a.Date,
                    Hours = a.Hours
                })
                .ToListAsync();

            return View(absences);
        }


        // GET: Absences/Details/5
        [Authorize(Roles = "Employee")]
        public async Task<IActionResult> Details(int id)
        {
            var absence = await _absenceRepository.GetByIdWithDetailsAsync(id);

            if (absence == null)
            {
                return NotFound();
            }

            return View(absence);
        }


        // GET: Absences/Create
        [Authorize(Roles = "Employee")]
        public async Task<IActionResult> Create()
        {
            var model = new AbsenceEntryViewModel
            {
                Date = DateTime.Today
            };

            await LoadClassesAsync(model);

            return View(model);
        }


        // POST: Absences/Create
        [Authorize(Roles = "Employee")]
        [HttpPost]
        public async Task<IActionResult> Create(AbsenceEntryViewModel model)
        {
            await ValidateSelectionAsync(model);

            if (!ModelState.IsValid)
            {
                await LoadFormDataAsync(model);

                return View(model);
            }

            var absence = new Absence
            {
                StudentId = model.StudentId!.Value,
                ClassSubjectId = model.ClassSubjectId!.Value,
                Date = model.Date!.Value,
                Hours = model.Hours!.Value
            };

            await _absenceRepository.CreateAsync(absence);

            TempData["Message"] = "Absence added successfully.";
            TempData["MessageType"] = "success";

            return RedirectToAction(nameof(Index));
        }


        // GET: Absences/Edit/5
        [Authorize(Roles = "Employee")]
        public async Task<IActionResult> Edit(int id)
        {
            var absence = await _absenceRepository.GetByIdWithDetailsAsync(id);

            if (absence == null)
            {
                return NotFound();
            }

            var model = new AbsenceEntryViewModel
            {
                Id = absence.Id,
                ClassId = absence.ClassSubject.ClassId,
                ClassSubjectId = absence.ClassSubjectId,
                StudentId = absence.StudentId,
                Date = absence.Date,
                Hours = absence.Hours
            };

            await LoadFormDataAsync(model);

            return View(model);
        }


        // POST: Absences/Edit/5
        [Authorize(Roles = "Employee")]
        [HttpPost]
        public async Task<IActionResult> Edit(int id, AbsenceEntryViewModel model)
        {
            if (id != model.Id)
            {
                return NotFound();
            }

            var absence = await _absenceRepository.GetByIdAsync(id);

            if (absence == null)
            {
                return NotFound();
            }

            await ValidateSelectionAsync(model);

            if (!ModelState.IsValid)
            {
                await LoadFormDataAsync(model);

                return View(model);
            }

            absence.StudentId = model.StudentId!.Value;
            absence.ClassSubjectId = model.ClassSubjectId!.Value;
            absence.Date = model.Date!.Value;
            absence.Hours = model.Hours!.Value;

            await _absenceRepository.UpdateAsync(absence);

            TempData["Message"] = "Absence updated successfully.";
            TempData["MessageType"] = "success";

            return RedirectToAction(nameof(Index));
        }


        // GET: Absences/Delete/5
        [Authorize(Roles = "Employee")]
        public async Task<IActionResult> Delete(int id)
        {
            var absence = await _absenceRepository.GetByIdWithDetailsAsync(id);

            if (absence == null)
            {
                return NotFound();
            }

            return View(absence);
        }


        // POST: Absences/Delete/5
        [Authorize(Roles = "Employee")]
        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var absence = await _absenceRepository.GetByIdAsync(id);

            if (absence == null)
            {
                return NotFound();
            }

            await _absenceRepository.DeleteAsync(absence);

            TempData["Message"] = "Absence deleted successfully.";
            TempData["MessageType"] = "success";

            return RedirectToAction(nameof(Index));
        }


        // GET: Absences/GetSubjects?classId=5
        [Authorize(Roles = "Employee")]
        [HttpGet]
        public async Task<IActionResult> GetSubjects(int classId)
        {
            var classSubjects = await _classSubjectRepository.GetByClassIdAsync(classId);

            var subjects = classSubjects
                .OrderBy(cs => cs.Subject.Name)
                .Select(cs => new
                {
                    id = cs.Id,
                    name = cs.Subject.Name
                });

            return Json(subjects);
        }


        // GET: Absences/GetStudents?classId=5
        [Authorize(Roles = "Employee")]
        [HttpGet]
        public async Task<IActionResult> GetStudents(int classId)
        {
            var students = await _studentRepository.GetByClassIdWithUserAsync(classId);

            var result = students
                .OrderBy(s => s.User.FirstName)
                .ThenBy(s => s.User.LastName)
                .Select(s => new
                {
                    id = s.Id,
                    name = s.User.FullName
                });

            return Json(result);
        }


        // GET: Absences/Results
        [Authorize(Roles = "Employee")]
        public async Task<IActionResult> Results()
        {
            var absences = await _absenceRepository
                .GetAllWithDetails()
                .ToListAsync();

            var settings = await _schoolSettingRepository.GetCurrentAsync();

            var model = BuildAbsenceSummaries(
                absences,
                settings?.MaximumAbsencePercentage);

            model = model
                .OrderBy(a => a.StudentName)
                .ThenBy(a => a.SubjectName)
                .ToList();

            return View(model);
        }


        // GET: Absences/MyAbsences
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> MyAbsences()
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

            var absences = await _absenceRepository
                .GetAllWithDetails()
                .Where(a => a.StudentId == student.Id)
                .ToListAsync();

            var settings = await _schoolSettingRepository.GetCurrentAsync();

            var model = BuildAbsenceSummaries(
                absences,
                settings?.MaximumAbsencePercentage);

            model = model
                .OrderBy(a => a.SubjectName)
                .ToList();

            return View(model);
        }


        private async Task ValidateSelectionAsync(AbsenceEntryViewModel model)
        {
            if (!model.ClassId.HasValue)
            {
                return;
            }

            if (!await _classRepository.ExistAsync(model.ClassId.Value))
            {
                ModelState.AddModelError(nameof(model.ClassId), "The selected class does not exist.");

                return;
            }

            if (model.ClassSubjectId.HasValue)
            {
                var classSubjects = await _classSubjectRepository.GetByClassIdAsync(model.ClassId.Value);

                if (!classSubjects.Any(cs => cs.Id == model.ClassSubjectId.Value))
                {
                    ModelState.AddModelError(nameof(model.ClassSubjectId), "The selected subject does not belong to the selected class.");
                }
            }

            if (model.StudentId.HasValue)
            {
                var students = await _studentRepository.GetByClassIdWithUserAsync(model.ClassId.Value);

                if (!students.Any(
                    s => s.Id == model.StudentId.Value))
                {
                    ModelState.AddModelError(nameof(model.StudentId), "The selected student does not belong to the selected class.");
                }
            }
        }


        private async Task LoadFormDataAsync(AbsenceEntryViewModel model)
        {
            await LoadClassesAsync(model);
            await LoadSubjectsAsync(model);
            await LoadStudentsAsync(model);
        }


        private async Task LoadClassesAsync(AbsenceEntryViewModel model)
        {
            model.Classes = await _classRepository
                .GetAllWithCourse()
                .OrderBy(c => c.Name)
                .Select(c => new SelectListItem
                {
                    Value = c.Id.ToString(),
                    Text = $"{c.Name} - {c.AcademicYear}"
                })
                .ToListAsync();
        }


        private async Task LoadSubjectsAsync(
            AbsenceEntryViewModel model)
        {
            model.Subjects = new List<SelectListItem>();

            if (!model.ClassId.HasValue)
            {
                return;
            }

            var classSubjects = await _classSubjectRepository.GetByClassIdAsync(model.ClassId.Value);

            model.Subjects = classSubjects
                .OrderBy(cs => cs.Subject.Name)
                .Select(cs => new SelectListItem
                {
                    Value = cs.Id.ToString(),
                    Text = cs.Subject.Name
                })
                .ToList();
        }


        private async Task LoadStudentsAsync(AbsenceEntryViewModel model)
        {
            model.Students = new List<SelectListItem>();

            if (!model.ClassId.HasValue)
            {
                return;
            }

            var students = await _studentRepository.GetByClassIdWithUserAsync(model.ClassId.Value);

            model.Students = students
                .OrderBy(s => s.User.FirstName)
                .ThenBy(s => s.User.LastName)
                .Select(s => new SelectListItem
                {
                    Value = s.Id.ToString(),
                    Text = s.User.FullName
                })
                .ToList();
        }


        private List<AbsenceSummaryViewModel> BuildAbsenceSummaries(IEnumerable<Absence> absences, decimal? maximumAbsencePercentage)
        {
            return absences
                .GroupBy(a => new
                {
                    a.StudentId,
                    a.ClassSubjectId
                })
                .Select(group =>
                {
                    var firstAbsence = group.First();

                    var absenceHours = group.Sum(a => a.Hours);

                    var totalHours = firstAbsence.ClassSubject.Subject.TotalHours;

                    var absencePercentage = _absenceCalculationService.CalculateAbsencePercentage(absenceHours, totalHours);

                    bool? isExcluded = null;

                    if (maximumAbsencePercentage.HasValue)
                    {
                        isExcluded = _absenceCalculationService.IsExcluded(absencePercentage, maximumAbsencePercentage.Value);
                    }

                    return new AbsenceSummaryViewModel
                    {
                        StudentId = firstAbsence.StudentId,
                        StudentName = firstAbsence.Student.User.FullName,
                        ClassName = firstAbsence.ClassSubject.Class.Name,
                        AcademicYear = firstAbsence.ClassSubject.Class.AcademicYear,
                        SubjectName = firstAbsence.ClassSubject.Subject.Name,
                        TotalHours = totalHours,
                        AbsenceHours = absenceHours,
                        AbsencePercentage = absencePercentage,
                        MaximumAbsencePercentage = maximumAbsencePercentage,
                        IsExcluded = isExcluded,

                        Absences = group
                            .OrderByDescending(a => a.Date)
                            .Select(a => new AbsenceItemViewModel
                            {
                                Date = a.Date,
                                Hours = a.Hours
                            })
                            .ToList()
                    };
                })
                .ToList();
        }
    }
}