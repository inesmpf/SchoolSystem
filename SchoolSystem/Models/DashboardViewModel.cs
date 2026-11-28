using SchoolSystem.Data.Entities;

namespace SchoolSystem.Models
{
    public class DashboardViewModel
    {
        public string? FirstName { get; set; }


        // Admin
        public int UsersCount { get; set; }

        public int CoursesCount { get; set; }

        public int SubjectsCount { get; set; }

        public int PendingAlertsCount { get; set; }

        public List<Alert> PendingAlerts { get; set; } = new();


        // Employee
        public int ClassesCount { get; set; }

        public int ActiveStudentsCount { get; set; }

        public int GradesCount { get; set; }

        public int AbsencesCount { get; set; }


        // Student
        public bool EnrollmentPending { get; set; }

        public string? StudentCourseName { get; set; }

        public string? StudentClassName { get; set; }

        public string? StudentAcademicYear { get; set; }

        public int StudentSubjectsCount { get; set; }

        public decimal? StudentAverageGrade { get; set; }

        public int StudentAbsenceHours { get; set; }
    }
}