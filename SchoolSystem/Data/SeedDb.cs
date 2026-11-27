using Microsoft.EntityFrameworkCore;
using SchoolSystem.Data.Entities;
using SchoolSystem.Helpers;

namespace SchoolSystem.Data
{
    public class SeedDb
    {
        private readonly DataContext _context;
        private readonly IUserHelper _userHelper;


        public SeedDb(DataContext context, IUserHelper userHelper)
        {
            _context = context;
            _userHelper = userHelper;
        }


        /// <summary>
        /// Seeds the database with the initial application data
        /// </summary>
        /// <returns>Task</returns>
        public async Task SeedAsync()
        {
            await _context.Database.MigrateAsync();

            await _userHelper.CheckRoleAsync("Admin");
            await _userHelper.CheckRoleAsync("Employee");
            await _userHelper.CheckRoleAsync("Student");

            await AddUserAsync(
                "Admin",
                "User",
                "admin@email.com",
                "Admin");


            if (!await _context.Courses.AnyAsync())
            {
                AddCourse("Sciences and Technologies");
                AddCourse("Languages and Humanities");
                AddCourse("Socioeconomic Sciences");
                AddCourse("Visual Arts");

                await _context.SaveChangesAsync();
            }


            if (!await _context.Subjects.AnyAsync())
            {
                AddSubject("Portuguese", 4, 120);
                AddSubject("English", 3, 90);
                AddSubject("Philosophy", 3, 90);
                AddSubject("Physical Education", 2, 60);

                AddSubject("Mathematics A", 5, 150);
                AddSubject("Physics and Chemistry A", 5, 150);
                AddSubject("Biology and Geology", 5, 150);

                AddSubject("History A", 5, 150);
                AddSubject("Geography A", 4, 120);
                AddSubject("Economics A", 4, 120);
                AddSubject("Mathematics Applied to Social Sciences", 4, 120);

                AddSubject("Drawing A", 5, 150);
                AddSubject("Descriptive Geometry A", 4, 120);
                AddSubject("History of Culture and Arts", 4, 120);

                await _context.SaveChangesAsync();
            }


            if (!await _context.CourseSubjects.AnyAsync())
            {
                var courses = await _context.Courses.ToListAsync();
                var subjects = await _context.Subjects.ToListAsync();


                AddCourseSubject(courses, subjects,
                    "Sciences and Technologies",
                    "Portuguese");

                AddCourseSubject(courses, subjects,
                    "Sciences and Technologies",
                    "English");

                AddCourseSubject(courses, subjects,
                    "Sciences and Technologies",
                    "Philosophy");

                AddCourseSubject(courses, subjects,
                    "Sciences and Technologies",
                    "Physical Education");

                AddCourseSubject(courses, subjects,
                    "Sciences and Technologies",
                    "Mathematics A");

                AddCourseSubject(courses, subjects,
                    "Sciences and Technologies",
                    "Physics and Chemistry A");

                AddCourseSubject(courses, subjects,
                    "Sciences and Technologies",
                    "Biology and Geology");


                AddCourseSubject(courses, subjects,
                    "Languages and Humanities",
                    "Portuguese");

                AddCourseSubject(courses, subjects,
                    "Languages and Humanities",
                    "English");

                AddCourseSubject(courses, subjects,
                    "Languages and Humanities",
                    "Philosophy");

                AddCourseSubject(courses, subjects,
                    "Languages and Humanities",
                    "Physical Education");

                AddCourseSubject(courses, subjects,
                    "Languages and Humanities",
                    "History A");

                AddCourseSubject(courses, subjects,
                    "Languages and Humanities",
                    "Geography A");

                AddCourseSubject(courses, subjects,
                    "Languages and Humanities",
                    "Mathematics Applied to Social Sciences");


                AddCourseSubject(courses, subjects,
                    "Socioeconomic Sciences",
                    "Portuguese");

                AddCourseSubject(courses, subjects,
                    "Socioeconomic Sciences",
                    "English");

                AddCourseSubject(courses, subjects,
                    "Socioeconomic Sciences",
                    "Philosophy");

                AddCourseSubject(courses, subjects,
                    "Socioeconomic Sciences",
                    "Physical Education");

                AddCourseSubject(courses, subjects,
                    "Socioeconomic Sciences",
                    "Mathematics A");

                AddCourseSubject(courses, subjects,
                    "Socioeconomic Sciences",
                    "Economics A");

                AddCourseSubject(courses, subjects,
                    "Socioeconomic Sciences",
                    "Geography A");


                AddCourseSubject(courses, subjects,
                    "Visual Arts",
                    "Portuguese");

                AddCourseSubject(courses, subjects,
                    "Visual Arts",
                    "English");

                AddCourseSubject(courses, subjects,
                    "Visual Arts",
                    "Philosophy");

                AddCourseSubject(courses, subjects,
                    "Visual Arts",
                    "Physical Education");

                AddCourseSubject(courses, subjects,
                    "Visual Arts",
                    "Drawing A");

                AddCourseSubject(courses, subjects,
                    "Visual Arts",
                    "Descriptive Geometry A");

                AddCourseSubject(courses, subjects, "Visual Arts", "History of Culture and Arts");

                await _context.SaveChangesAsync();
            }


            if (!await _context.Classes.AnyAsync())
            {
                var courses = await _context.Courses.ToListAsync();

                AddClass(
                    "10ST1",
                    "2026/2027",
                    Class.ClassShift.Day,
                    courses.First(c => c.Name == "Sciences and Technologies"));

                AddClass(
                    "10LH1",
                    "2026/2027",
                    Class.ClassShift.Day,
                    courses.First(c => c.Name == "Languages and Humanities"));

                AddClass(
                    "10SS1",
                    "2026/2027",
                    Class.ClassShift.Day,
                    courses.First(c => c.Name == "Socioeconomic Sciences"));

                AddClass(
                    "10VA1",
                    "2026/2027",
                    Class.ClassShift.Day,
                    courses.First(c => c.Name == "Visual Arts"));

                await _context.SaveChangesAsync();
            }


            if (!await _context.ClassSubjects.AnyAsync())
            {
                var classes = await _context.Classes.ToListAsync();
                var courseSubjects = await _context.CourseSubjects.ToListAsync();

                foreach (var schoolClass in classes)
                {
                    AddClassSubjects(
                        schoolClass,
                        courseSubjects.Where(
                            cs => cs.CourseId == schoolClass.CourseId));
                }

                await _context.SaveChangesAsync();
            }


            if (!await _context.SchoolPeriods.AnyAsync())
            {
                foreach (var term in Enum.GetValues<SchoolTerm>())
                {
                    AddSchoolPeriod("2026/2027", term);
                }

                await _context.SaveChangesAsync();
            }

        }


        private async Task<User> AddUserAsync(string firstName, string lastName, string email, string role)
        {
            var user = await _userHelper.GetUserByEmailAsync(email);

            if (user == null)
            {
                user = new User
                {
                    FirstName = firstName,
                    LastName = lastName,
                    Email = email,
                    UserName = email
                };

                var result = await _userHelper.AddUserAsync(user, "123456");

                if (!result.Succeeded)
                {
                    throw new InvalidOperationException($"Could not create {email} in seeder");
                }

                var token = await _userHelper.GenerateEmailConfirmationTokenAsync(user);

                await _userHelper.ConfirmEmailAsync(user, token);
            }

            var isInRole =
                await _userHelper.IsUserInRoleAsync(user, role);

            if (!isInRole)
            {
                await _userHelper.AddUserToRoleAsync(user, role);
            }

            return user;
        }


        private void AddSchoolPeriod(string academicYear, SchoolTerm term)
        {
            _context.SchoolPeriods.Add(new SchoolPeriod
            {
                AcademicYear = academicYear,
                Term = term,
                IsClosed = false
            });
        }


        private void AddCourse(string name)
        {
            _context.Courses.Add(new Course
            {
                Name = name
            });
        }


        private void AddSubject(string name, int weeklyHours, int totalHours)
        {
            _context.Subjects.Add(new Subject
            {
                Name = name,
                WeeklyHours = weeklyHours,
                TotalHours = totalHours
            });
        }


        private void AddCourseSubject(List<Course> courses, List<Subject> subjects, string courseName, string subjectName)
        {
            var course = courses.First(c => c.Name == courseName);
            var subject = subjects.First(s => s.Name == subjectName);

            _context.CourseSubjects.Add(new CourseSubject
            {
                CourseId = course.Id,
                SubjectId = subject.Id
            });
        }

        private void AddClass(string name, string academicYear, Class.ClassShift shift, Course course)
        {
            _context.Classes.Add(new Class
            {
                Name = name,
                AcademicYear = academicYear,
                Shift = shift,
                CourseId = course.Id
            });
        }


        private void AddClassSubjects(Class schoolClass, IEnumerable<CourseSubject> courseSubjects)
        {
            foreach (var courseSubject in courseSubjects)
            {
                _context.ClassSubjects.Add(new ClassSubject
                {
                    ClassId = schoolClass.Id,
                    SubjectId = courseSubject.SubjectId
                });
            }
        }
    }
}