using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SchoolSystem.Data.Repositories;
using SchoolSystem.Helpers;
using SchoolSystem.Models;
using SchoolSystem.Services;

namespace SchoolSystem.Controllers
{
    public class HomeController : Controller
    {
        private readonly IUserHelper _userHelper;
        private readonly ICourseRepository _courseRepository;
        private readonly ISubjectRepository _subjectRepository;
        private readonly IClassRepository _classRepository;
        private readonly IClassSubjectRepository _classSubjectRepository;
        private readonly IStudentRepository _studentRepository;
        private readonly IGradeRepository _gradeRepository;
        private readonly IAbsenceRepository _absenceRepository;
        private readonly IAlertRepository _alertRepository;
        private readonly IGradeCalculationService _gradeCalculationService;


        public HomeController(
            IUserHelper userHelper,
            ICourseRepository courseRepository,
            ISubjectRepository subjectRepository,
            IClassRepository classRepository,
            IClassSubjectRepository classSubjectRepository,
            IStudentRepository studentRepository,
            IGradeRepository gradeRepository,
            IAbsenceRepository absenceRepository,
            IAlertRepository alertRepository,
            IGradeCalculationService gradeCalculationService)
        {
            _userHelper = userHelper;
            _courseRepository = courseRepository;
            _subjectRepository = subjectRepository;
            _classRepository = classRepository;
            _classSubjectRepository = classSubjectRepository;
            _studentRepository = studentRepository;
            _gradeRepository = gradeRepository;
            _absenceRepository = absenceRepository;
            _alertRepository = alertRepository;
            _gradeCalculationService = gradeCalculationService;
        }


        // GET: Home
        public async Task<IActionResult> Index()
        {
            var model = new DashboardViewModel();

            if (User.Identity?.IsAuthenticated != true)
            {
                return View(model);
            }

            var user = await _userHelper.GetUserByEmailAsync(User.Identity.Name!);

            if (user != null)
            {
                model.FirstName = user.FirstName;
            }


            if (User.IsInRole("Admin"))
            {
                await LoadAdminDashboardAsync(model);
            }

            else if (User.IsInRole("Employee"))
            {
                await LoadEmployeeDashboardAsync(model);
            }

            else if (User.IsInRole("Student") && user != null)
            {
                await LoadStudentDashboardAsync(model, user.Id);
            }


            return View(model);
        }


        private async Task LoadAdminDashboardAsync(DashboardViewModel model)
        {
            model.UsersCount = await _userHelper.GetAllUsers().CountAsync();

            model.CoursesCount = await _courseRepository.GetAll().CountAsync();

            model.SubjectsCount = await _subjectRepository.GetAll().CountAsync();


            var pendingAlerts = _alertRepository
                .GetAllWithUser()
                .Where(a => !a.IsResolved)
                .OrderByDescending(a => a.CreatedAt);


            model.PendingAlertsCount = await pendingAlerts.CountAsync();

            model.PendingAlerts = await pendingAlerts.Take(3).ToListAsync();
        }


        private async Task LoadEmployeeDashboardAsync(DashboardViewModel model)
        {
            model.ClassesCount = await _classRepository.GetAll().CountAsync();

            model.ActiveStudentsCount = await _studentRepository
                    .GetAllActiveWithUserAndEnrollments()
                    .CountAsync();

            model.GradesCount = await _gradeRepository.GetAll().CountAsync();

            model.AbsencesCount = await _absenceRepository.GetAll().CountAsync();
        }


        private async Task LoadStudentDashboardAsync(DashboardViewModel model, string userId)
        {
            var student = await _studentRepository.GetAllActiveWithUserAndEnrollments().FirstOrDefaultAsync(s => s.UserId == userId);


            if (student == null)
            {
                model.EnrollmentPending = true;

                return;
            }


            var activeEnrollment = student.Enrollments.FirstOrDefault(e => e.IsActive);


            if (activeEnrollment == null)
            {
                model.EnrollmentPending = true;

                return;
            }


            var schoolClass = await _classRepository.GetByIdWithCourseAsync(activeEnrollment.ClassId);


            if (schoolClass == null)
            {
                model.EnrollmentPending = true;

                return;
            }


            model.StudentCourseName = schoolClass.Course.Name;

            model.StudentClassName = schoolClass.Name;

            model.StudentAcademicYear = schoolClass.AcademicYear;


            var classSubjects = await _classSubjectRepository .GetByClassIdAsync(schoolClass.Id);

            model.StudentSubjectsCount = classSubjects.Count;


            var grades = await _gradeRepository
                .GetAllWithDetails()
                .Where(g =>
                    g.StudentId == student.Id &&
                    g.SchoolPeriod.AcademicYear ==
                    schoolClass.AcademicYear)
                .ToListAsync();


            var subjectAverages = grades
                .GroupBy(g => g.ClassSubjectId)
                .Select(group => _gradeCalculationService
                .CalculateFinalAverage(group))
                .Where(average => average.HasValue)
                .Select(average => average!.Value)
                .ToList();


            if (subjectAverages.Count > 0)
            {
                model.StudentAverageGrade = Math.Round(
                        subjectAverages.Average(), 2);
            }


            model.StudentAbsenceHours = await _absenceRepository
                    .GetAllWithDetails()
                    .Where(a =>
                        a.StudentId == student.Id &&
                        a.ClassSubject.Class.AcademicYear ==
                        schoolClass.AcademicYear)
                    .SumAsync(a => (int?)a.Hours) ?? 0;
        }
    }
}